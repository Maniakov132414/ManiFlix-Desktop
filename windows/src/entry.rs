#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

#[cfg(not(windows))]
include!("main.rs");

#[cfg(windows)]
mod native_host;

#[cfg(windows)]
fn main() {
    std::process::exit(native_host::launch());
}
