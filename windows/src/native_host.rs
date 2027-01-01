//! Load the bundled Windows presentation framework in this process.
use std::{ffi::OsStr, io, os::windows::ffi::OsStrExt};
use windows_sys::Win32::System::LibraryLoader::{
    GetProcAddress, LoadLibraryExW, LOAD_LIBRARY_SEARCH_DEFAULT_DIRS,
    LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR,
};
use windows_sys::Win32::UI::WindowsAndMessaging::{MessageBoxW, MB_ICONERROR, MB_OK};

fn wide(value: impl AsRef<OsStr>) -> Vec<u16> {
    value.as_ref().encode_wide().chain([0]).collect()
}

type Startup =
    unsafe extern "C" fn(i32, *const *const u16, *const u16, *const u16, *const u16) -> i32;
fn run() -> io::Result<i32> {
    let exe = std::env::current_exe()?;
    let base = exe.parent().unwrap().join("Native");
    let library = wide(base.join("hostfxr.dll"));
    let app = wide(base.join("ManiFlix.dll"));
    let runtime = wide(&base);
    let host = wide(exe);
    let args: Vec<_> = std::env::args_os().map(wide).collect();
    let mut argv: Vec<_> = args.iter().map(|v| v.as_ptr()).collect();
    argv.push(std::ptr::null());
    // SAFETY: hostfxr.h declares hostfxr_main_startupinfo with the Startup ABI.
    // All UTF-16 buffers live through the call, and hostfxr remains loaded until exit.
    unsafe {
        let handle = LoadLibraryExW(
            library.as_ptr(),
            std::ptr::null_mut(),
            LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | LOAD_LIBRARY_SEARCH_DEFAULT_DIRS,
        );
        if handle.is_null() {
            return Err(io::Error::last_os_error());
        }
        let entry = GetProcAddress(handle, c"hostfxr_main_startupinfo".as_ptr().cast())
            .ok_or_else(io::Error::last_os_error)?;
        let start: Startup = std::mem::transmute(entry);
        Ok(start(
            args.len() as i32,
            argv.as_ptr(),
            host.as_ptr(),
            runtime.as_ptr(),
            app.as_ptr(),
        ))
    }
}

pub fn launch() -> i32 {
    match run() {
        Ok(code) => code,
        Err(err) => {
            if !std::env::args_os().any(|v| v == "--self-test" || v == "--preview") {
                let msg = wide(format!(
                    "Không mở được ManiFlix. Vui lòng cài lại ứng dụng.\n{err}"
                ));
                unsafe {
                    MessageBoxW(
                        std::ptr::null_mut(),
                        msg.as_ptr(),
                        wide("ManiFlix").as_ptr(),
                        MB_ICONERROR | MB_OK,
                    );
                }
            }
            1
        }
    }
}
