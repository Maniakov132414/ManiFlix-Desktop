fn main() {
    #[cfg(target_os = "windows")]
    {
        println!("cargo:rerun-if-changed=assets/icon.ico");
        if std::env::var("CARGO_CFG_TARGET_ENV").as_deref() == Ok("gnu") {
            // Link the resource object directly. Archive extraction drops unreferenced icons.
            let out = std::path::PathBuf::from(std::env::var_os("OUT_DIR").unwrap());
            let rc = out.join("icon.rc");
            let obj = out.join("icon.o");
            std::fs::write(&rc, "1 ICON \"assets/icon.ico\"\n").unwrap();
            assert!(std::process::Command::new("windres")
                .arg(&rc)
                .args(["-O", "coff", "-o"])
                .arg(&obj)
                .status()
                .unwrap()
                .success());
            println!("cargo:rustc-link-arg={}", obj.display());
            return;
        }
        let mut res = winres::WindowsResource::new();
        res.set_icon("assets/icon.ico");
        res.compile()
            .expect("Failed to compile Windows icon resource");
    }
}
