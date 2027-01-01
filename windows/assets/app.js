(() => {
  // The embedded player owns its clock. Never remount it on a fullscreen transition.
  window.addEventListener('message', event => {
    const frame = document.getElementById('musicFrame');
    if (!frame || event.source !== frame.contentWindow || event.origin !== location.origin ||
        typeof event.data?.mfCinema !== 'boolean') return;
    const expanded = event.data.mfCinema;
    Object.assign(frame.style, {
      position: expanded ? 'fixed' : '', inset: expanded ? '0' : '',
      zIndex: expanded ? '2147483600' : '', width: expanded ? '100vw' : '100%',
      height: expanded ? '100vh' : 'calc(100vh - 110px)'
    });
  });
  const APP_VERSION = '3.6.13';
  const APP_BUILD = 379;

  const LS_SEASONAL_ENABLED = 'mf.seasonalEnabled';
  const VALID_SEASONS = ['newyear', 'christmas', 'tet', 'valentine', 'hungkings', 'reunification', 'nationalday', 'midautumn', 'halloween'];
  const VALID_XMAS_PAL = ['pine', 'crimson', 'frost'];
  const SEASON_META = {
    newyear: {
      label: 'Tết Dương Lịch',
      badge: 'CHÚC MỪNG NĂM MỚI · HAPPY NEW YEAR',
      title: 'Tuyển Tập Phim Chào Năm Mới',
      desc: 'Khởi đầu năm mới rực rỡ cùng những bộ phim đặc sắc nhất trên ManiFlix.',
      randomLabel: 'Random Phim Năm Mới'
    },
    christmas: {
      label: 'Giáng Sinh',
      badge: 'GIÁNG SINH AN LÀNH',
      title: 'Tuyển Tập Phim Mùa Giáng Sinh',
      desc: 'Chúc bạn một mùa Giáng Sinh ấm áp bên những thước phim yêu thích.',
      randomLabel: 'Random Phim Noel'
    },
    tet: {
      label: 'Tết Nguyên Đán',
      badge: 'CHÚC MỪNG NĂM MỚI · AN KHANG THỊNH VƯỢNG',
      title: 'Tuyển Tập Phim Xuân Sum Vầy',
      desc: 'Vạn sự như ý, khai xuân rộn ràng cùng những bộ phim chiếu rạp đặc sắc.',
      randomLabel: 'Random Phim Tết'
    },
    valentine: {
      label: 'Valentine',
      badge: "VALENTINE NGỌT NGÀO · HAPPY VALENTINE'S DAY",
      title: 'Tuyển Tập Phim Lãng Mạn 14/02',
      desc: 'Gửi trọn yêu thương cùng những câu chuyện tình cảm đáng nhớ nhất.',
      randomLabel: 'Random Phim Tình Cảm'
    },
    hungkings: {
      label: 'Giỗ Tổ Hùng Vương',
      badge: 'GIỖ TỔ HÙNG VƯƠNG · UỐNG NƯỚC NHỚ NGUỒN',
      title: 'Tuyển Tập Phim Lịch Sử & Văn Hóa Việt',
      desc: 'Hướng về cội nguồn dân tộc cùng những thước phim lịch sử, cổ trang đặc sắc.',
      randomLabel: 'Random Phim Lịch Sử'
    },
    reunification: {
      label: 'Đại lễ 30/04 – 01/05',
      badge: 'CHÀO MỪNG ĐẠI LỄ 30/04 – 01/05 · TỰ HÀO VIỆT NAM',
      title: 'Tuyển Tập Phim Lịch Sử & Điện Ảnh Việt',
      desc: 'Kỷ niệm ngày Giải phóng miền Nam, Thống nhất đất nước và Quốc tế Lao động.',
      randomLabel: 'Random Phim Việt Nam'
    },
    nationalday: {
      label: 'Quốc Khánh 02/09',
      badge: 'CHÀO MỪNG QUỐC KHÁNH 02/09 · ĐỘC LẬP – TỰ DO – HẠNH PHÚC',
      title: 'Tuyển Tập Phim Mừng Lễ Quốc Khánh',
      desc: 'Hòa chung không khí Quốc Khánh 02/09 cùng kho phim chọn lọc trên ManiFlix.',
      randomLabel: 'Random Phim Quốc Khánh'
    },
    midautumn: {
      label: 'Tết Trung Thu',
      badge: 'TRUNG THU ĐOÀN VIÊN · VUI TẾT TRÔNG TRĂNG',
      title: 'Tuyển Tập Phim Đêm Trăng Rằm',
      desc: 'Chúc bạn và gia đình một mùa Trung Thu sum họp, trọn vẹn niềm vui.',
      randomLabel: 'Random Phim Trung Thu'
    },
    halloween: {
      label: 'Halloween',
      badge: 'HAPPY HALLOWEEN · ĐÊM HỘI HÓA TRANG',
      title: 'Tuyển Tập Phim Kinh Dị & Bí Ẩn',
      desc: 'Sẵn sàng cho những giây phút hồi hộp và rùng rợn trong đêm Halloween.',
      randomLabel: 'Random Phim Halloween'
    }
  };
  const SEASON_ACCENTS = {
    christmas: {
      pine:    { accent: '#dc2626', accent2: '#ef4444', gold: '#fbbf24' },
      crimson: { accent: '#e11d48', accent2: '#fb7185', gold: '#fcd34d' },
      frost:   { accent: '#38bdf8', accent2: '#7dd3fc', gold: '#e2e8f0' }
    },
    newyear: [
      { accent: '#eab308', accent2: '#38bdf8', gold: '#fde047' },
      { accent: '#6366f1', accent2: '#fbbf24', gold: '#fde68a' },
      { accent: '#10b981', accent2: '#facc15', gold: '#fef08a' }
    ],
    hungkings: [
      { accent: '#d97706', accent2: '#b45309', gold: '#fde68a' },
      { accent: '#f59e0b', accent2: '#dc2626', gold: '#fef08a' },
      { accent: '#ca8a04', accent2: '#059669', gold: '#fde047' }
    ],
    reunification: [
      { accent: '#dc2626', accent2: '#facc15', gold: '#fde047' },
      { accent: '#b91c1c', accent2: '#fbbf24', gold: '#fef08a' },
      { accent: '#ef4444', accent2: '#fde047', gold: '#fef9c3' }
    ],
    nationalday: [
      { accent: '#e11d48', accent2: '#fbbf24', gold: '#fef08a' },
      { accent: '#dc2626', accent2: '#facc15', gold: '#fde047' },
      { accent: '#b91c1c', accent2: '#f59e0b', gold: '#fde68a' }
    ],
    tet: [
      { accent: '#ef4444', accent2: '#f59e0b', gold: '#fde047' },
      { accent: '#fb7185', accent2: '#10b981', gold: '#f9a8d4' },
      { accent: '#eab308', accent2: '#dc2626', gold: '#fef08a' }
    ],
    valentine: [
      { accent: '#f43f5e', accent2: '#fb7185', gold: '#fda4af' },
      { accent: '#f472b6', accent2: '#fda4af', gold: '#fbcfe8' },
      { accent: '#be123c', accent2: '#fb7185', gold: '#fecdd3' }
    ],
    midautumn: [
      { accent: '#f59e0b', accent2: '#fbbf24', gold: '#fef08a' },
      { accent: '#ea580c', accent2: '#facc15', gold: '#fde047' },
      { accent: '#8b5cf6', accent2: '#fde047', gold: '#fef08a' }
    ],
    halloween: [
      { accent: '#f97316', accent2: '#a855f7', gold: '#fb923c' },
      { accent: '#10b981', accent2: '#f97316', gold: '#6ee7b7' },
      { accent: '#dc2626', accent2: '#fb923c', gold: '#fca5a5' }
    ]
  };
  const SEASON_SCENES_960 = {
    christmas: '<defs><radialGradient id="xm-bulb-g" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#fef08a"/><stop offset="50%" stop-color="#f59e0b" stop-opacity="0.45"/><stop offset="100%" stop-color="#f59e0b" stop-opacity="0"/></radialGradient><radialGradient id="xm-bulb-r" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#fca5a5"/><stop offset="50%" stop-color="#ef4444" stop-opacity="0.45"/><stop offset="100%" stop-color="#ef4444" stop-opacity="0"/></radialGradient></defs><path d="M0,11 Q120,26 240,10 Q360,24 480,12 Q600,26 720,10 Q840,24 960,12" fill="none" stroke="rgba(203,213,225,0.45)" stroke-width="1.6"/><g class="mf-anim-twinkle-1"><circle cx="140" cy="18" r="14" fill="url(#xm-bulb-g)"/><circle cx="140" cy="18" r="3.5" fill="#fef08a"/><circle cx="480" cy="14" r="14" fill="url(#xm-bulb-g)"/><circle cx="480" cy="14" r="3.5" fill="#fef08a"/><circle cx="755" cy="16" r="15" fill="url(#xm-bulb-g)"/><circle cx="755" cy="16" r="3.8" fill="#fef08a"/></g><g class="mf-anim-twinkle-2"><circle cx="310" cy="16" r="14" fill="url(#xm-bulb-r)"/><circle cx="310" cy="16" r="3.5" fill="#fca5a5"/><circle cx="620" cy="20" r="16" fill="url(#xm-bulb-r)"/><circle cx="620" cy="20" r="4" fill="#fca5a5"/></g><path d="M0,0 L165,0 Q110,36 48,46 Q18,56 0,88 Z" fill="#064e3b" opacity="0.72"/><path d="M960,0 L775,0 Q835,40 904,52 Q936,64 960,96 Z" fill="#064e3b" opacity="0.72"/><circle cx="72" cy="28" r="4.8" fill="#dc2626"/><circle cx="81" cy="34" r="4.2" fill="#ef4444"/><circle cx="880" cy="32" r="5" fill="#dc2626"/><circle cx="890" cy="25" r="4.2" fill="#ef4444"/><g transform="translate(650,92)"><g class="mf-anim-spin" style="transform-origin:0 0;" opacity="0.58"><g stroke="#e0f2fe" stroke-width="1.6" stroke-linecap="round"><line x1="0" y1="-26" x2="0" y2="26"/><line x1="-22.5" y1="-13" x2="22.5" y2="13"/><line x1="-22.5" y1="13" x2="22.5" y2="-13"/><circle cx="0" cy="0" r="5" fill="#bae6fd" stroke="none"/></g></g></g><g transform="translate(555,148)"><g class="mf-anim-float" style="transform-origin:0 0;"><g stroke="#bae6fd" stroke-width="1.3" stroke-linecap="round" opacity="0.46"><line x1="0" y1="-16" x2="0" y2="16"/><line x1="-14" y1="-8" x2="14" y2="8"/><line x1="-14" y1="8" x2="14" y2="-8"/></g></g></g>',
    newyear: '<defs><radialGradient id="ny-g1" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#fef08a" stop-opacity="0.75"/><stop offset="45%" stop-color="#eab308" stop-opacity="0.22"/><stop offset="100%" stop-color="#eab308" stop-opacity="0"/></radialGradient><radialGradient id="ny-c1" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#7dd3fc" stop-opacity="0.65"/><stop offset="50%" stop-color="#0284c7" stop-opacity="0.18"/><stop offset="100%" stop-color="#0284c7" stop-opacity="0"/></radialGradient><linearGradient id="ny-beam" x1="0" y1="0" x2="1" y2="0"><stop offset="0%" stop-color="#fde047" stop-opacity="0"/><stop offset="50%" stop-color="#fde047" stop-opacity="0.14"/><stop offset="100%" stop-color="#38bdf8" stop-opacity="0"/></linearGradient></defs><polygon class="mf-anim-sweep" points="-120,240 -20,0 140,0 40,240" fill="url(#ny-beam)"/><g transform="translate(640,88)"><g class="mf-anim-burst-1" style="transform-origin:0 0;"><circle cx="0" cy="0" r="76" fill="url(#ny-g1)"/><g stroke="#fde047" stroke-linecap="round"><line x1="0" y1="-58" x2="0" y2="-14" stroke-width="2.2"/><line x1="0" y1="14" x2="0" y2="58" stroke-width="2.2"/><line x1="-58" y1="0" x2="-14" y2="0" stroke-width="2.2"/><line x1="14" y1="0" x2="58" y2="0" stroke-width="2.2"/><line x1="-42" y1="-42" x2="-10" y2="-10" stroke-width="1.8"/><line x1="10" y1="10" x2="42" y2="42" stroke-width="1.8"/><line x1="42" y1="-42" x2="10" y2="-10" stroke-width="1.8"/><line x1="-10" y1="10" x2="-42" y2="42" stroke-width="1.8"/><circle cx="0" cy="-64" r="2.4" fill="#ffffff" stroke="none"/><circle cx="64" cy="0" r="2.4" fill="#38bdf8" stroke="none"/><circle cx="-46" cy="46" r="2.2" fill="#fef08a" stroke="none"/><circle cx="46" cy="46" r="2.2" fill="#f472b6" stroke="none"/></g></g></g><g transform="translate(745,136)"><g class="mf-anim-burst-2" style="transform-origin:0 0;"><circle cx="0" cy="0" r="54" fill="url(#ny-c1)"/><g stroke="#38bdf8" stroke-linecap="round" opacity="0.88"><line x1="0" y1="-40" x2="0" y2="-10" stroke-width="1.8"/><line x1="0" y1="10" x2="0" y2="40" stroke-width="1.8"/><line x1="-40" y1="0" x2="-10" y2="0" stroke-width="1.8"/><line x1="10" y1="0" x2="40" y2="0" stroke-width="1.8"/></g></g></g><path d="M14,36 Q14,14 36,14 M946,36 Q946,14 924,14 M14,204 Q14,226 36,226 M946,204 Q946,226 924,226" fill="none" stroke="#eab308" stroke-width="1.8" stroke-linecap="round" opacity="0.8"/>',
    tet: '<defs><radialGradient id="tet-lan" cx="50%" cy="45%" r="55%"><stop offset="0%" stop-color="#fef08a" stop-opacity="0.55"/><stop offset="55%" stop-color="#dc2626" stop-opacity="0.25"/><stop offset="100%" stop-color="#dc2626" stop-opacity="0"/></radialGradient></defs><path d="M14,36 Q14,14 36,14 M946,36 Q946,14 924,14 M14,204 Q14,226 36,226 M946,204 Q946,226 924,226" fill="none" stroke="#fbbf24" stroke-width="1.8" stroke-linecap="round" opacity="0.82"/><path d="M510,0 Q610,36 740,14 Q815,2 910,30" fill="none" stroke="#78350f" stroke-width="4.2" stroke-linecap="round"/><g transform="translate(565,58)"><circle cx="0" cy="-6" r="4.2" fill="#fde047"/><circle cx="5.7" cy="-1.8" r="4.2" fill="#facc15"/><circle cx="3.5" cy="4.9" r="4.2" fill="#fde047"/><circle cx="-3.5" cy="4.9" r="4.2" fill="#facc15"/><circle cx="-5.7" cy="-1.8" r="4.2" fill="#fde047"/><circle cx="0" cy="0" r="2.2" fill="#dc2626"/></g><g transform="translate(612,18)"><g class="mf-anim-sway" style="transform-origin:0 0;"><g transform="translate(0,54)"><circle cx="0" cy="0" r="42" fill="url(#tet-lan)"/><line x1="0" y1="-54" x2="0" y2="-22" stroke="#fde047" stroke-width="1.6"/><rect x="-15" y="-22" width="30" height="38" rx="13" fill="#dc2626" stroke="#fbbf24" stroke-width="2"/><line x1="0" y1="19" x2="0" y2="38" stroke="#fbbf24" stroke-width="2"/></g></g></g><g transform="translate(705,18)"><g class="mf-anim-sway-2" style="transform-origin:0 0;"><g transform="translate(0,68) scale(0.82)"><circle cx="0" cy="0" r="42" fill="url(#tet-lan)"/><line x1="0" y1="-68" x2="0" y2="-22" stroke="#fde047" stroke-width="1.6"/><rect x="-15" y="-22" width="30" height="38" rx="13" fill="#b91c1c" stroke="#fbbf24" stroke-width="2"/><line x1="0" y1="19" x2="0" y2="38" stroke="#fbbf24" stroke-width="2"/></g></g></g>',
    valentine: '<defs><radialGradient id="val-glow" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#fb7185" stop-opacity="0.42"/><stop offset="100%" stop-color="#fb7185" stop-opacity="0"/></radialGradient></defs><path d="M430,220 C510,165 560,70 645,115 C715,152 750,52 820,24" fill="none" stroke="rgba(253,164,175,0.42)" stroke-width="3.2" stroke-linecap="round"/><g transform="translate(640,96)"><g class="mf-anim-float" style="transform-origin:0 0;"><circle cx="0" cy="0" r="56" fill="url(#val-glow)"/><path d="M0,28 C-26,8 -34,-20 -20,-30 A15,15 0 0 1 0,-20 A15,15 0 0 1 20,-30 C34,-20 26,8 0,28 Z" fill="#f43f5e" fill-opacity="0.78" stroke="#ffe4e6" stroke-width="1.6"/></g></g><g class="mf-anim-float-2"><circle cx="555" cy="150" r="36" fill="url(#val-glow)"/><path d="M726,82 C715,73 712,62 718,57 A6.5,6.5 0 0 1 726,61 A6.5,6.5 0 0 1 734,57 C740,62 737,73 726,82 Z" fill="#fda4af" fill-opacity="0.86" stroke="#fff1f2" stroke-width="1.1"/></g>',
    hungkings: '<defs><radialGradient id="hk-aura" cx="50%" cy="50%" r="55%"><stop offset="0%" stop-color="#fbbf24" stop-opacity="0.34"/><stop offset="60%" stop-color="#92400e" stop-opacity="0.14"/><stop offset="100%" stop-color="#451a03" stop-opacity="0"/></radialGradient></defs><circle cx="640" cy="120" r="165" fill="url(#hk-aura)"/><g transform="translate(640,120)"><g class="mf-anim-spin" style="transform-origin:0 0;" opacity="0.62"><circle cx="0" cy="0" r="92" fill="none" stroke="#fbbf24" stroke-width="1.6" stroke-dasharray="6 4"/><circle cx="0" cy="0" r="64" fill="none" stroke="#f59e0b" stroke-width="1.4" stroke-dasharray="3 3"/><circle cx="0" cy="0" r="24" fill="rgba(251,191,36,0.22)" stroke="#fde68a" stroke-width="1.6"/><polygon points="0,-52 7,-14 48,-24 14,-3 38,34 0,14 -38,34 -14,-3 -48,-24 -7,-14" fill="#fde68a" opacity="0.5"/></g></g><path d="M14,36 Q14,14 36,14 M946,36 Q946,14 924,14 M14,204 Q14,226 36,226 M946,204 Q946,226 924,226" fill="none" stroke="#f59e0b" stroke-width="1.8" stroke-linecap="round" opacity="0.82"/>',
    reunification: '<defs><linearGradient id="re-flag" x1="0" y1="0" x2="1" y2="0.12"><stop offset="0%" stop-color="#dc2626" stop-opacity="0"/><stop offset="22%" stop-color="#dc2626" stop-opacity="0.62"/><stop offset="76%" stop-color="#b91c1c" stop-opacity="0.48"/><stop offset="100%" stop-color="#7f1d1d" stop-opacity="0"/></linearGradient><radialGradient id="re-star-g" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#fde047" stop-opacity="0.56"/><stop offset="100%" stop-color="#fde047" stop-opacity="0"/></radialGradient></defs><path d="M430,22 Q540,48 640,20 T845,34 L845,156 Q740,128 640,152 T430,136 Z" fill="url(#re-flag)"/><circle cx="640" cy="96" r="64" fill="url(#re-star-g)" class="mf-anim-twinkle-1"/><g transform="translate(640,96)"><g class="mf-anim-float" style="transform-origin:0 0;"><polygon points="0,-34 9.3,-11.2 33,-9 14.8,7.2 20.4,31 0,18.2 -20.4,31 -14.8,7.2 -33,-9 -9.3,-11.2" fill="#fde047" stroke="#fef9c3" stroke-width="1.3"/></g></g><path d="M14,36 Q14,14 36,14 M946,36 Q946,14 924,14 M14,204 Q14,226 36,226 M946,204 Q946,226 924,226" fill="none" stroke="#fde047" stroke-width="1.8" stroke-linecap="round" opacity="0.82"/>',
    nationalday: '<defs><radialGradient id="nd-glow" cx="50%" cy="60%" r="55%"><stop offset="0%" stop-color="#fbbf24" stop-opacity="0.48"/><stop offset="65%" stop-color="#e11d48" stop-opacity="0.18"/><stop offset="100%" stop-color="#e11d48" stop-opacity="0"/></radialGradient></defs><circle cx="640" cy="145" r="118" fill="url(#nd-glow)" class="mf-anim-twinkle-1"/><g transform="translate(640,62)"><polygon points="0,-24 6.6,-7.8 23.2,-6.4 10.5,5.1 14.4,21.8 0,12.9 -14.4,21.8 -10.5,5.1 -23.2,-6.4 -6.6,-7.8" fill="#fef08a" stroke="#fbbf24" stroke-width="1"/></g><path d="M14,36 Q14,14 36,14 M946,36 Q946,14 924,14 M14,204 Q14,226 36,226 M946,204 Q946,226 924,226" fill="none" stroke="#fbbf24" stroke-width="1.8" stroke-linecap="round" opacity="0.82"/>',
    midautumn: '<defs><radialGradient id="ma-moon" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#fef9c3" stop-opacity="0.95"/><stop offset="55%" stop-color="#fde047" stop-opacity="0.32"/><stop offset="100%" stop-color="#fde047" stop-opacity="0"/></radialGradient></defs><circle cx="695" cy="84" r="88" fill="url(#ma-moon)" class="mf-anim-twinkle-1"/><circle cx="695" cy="84" r="44" fill="#fef08a"/><g transform="translate(565,0)"><g class="mf-anim-sway" style="transform-origin:0 0;"><g transform="translate(0,78)"><line x1="0" y1="-78" x2="0" y2="-28" stroke="#fde047" stroke-width="1.4"/><polygon points="0,-28 7.5,-9 27,-7 12.5,6 16.5,25 0,15.5 -16.5,25 -12.5,6 -27,-7 -7.5,-9" fill="#ef4444" fill-opacity="0.88" stroke="#fde047" stroke-width="1.6"/><circle cx="0" cy="0" r="6" fill="#fef08a"/></g></g></g>',
    halloween: '<defs><radialGradient id="hw-moon" cx="50%" cy="50%" r="50%"><stop offset="0%" stop-color="#e9d5ff" stop-opacity="0.92"/><stop offset="55%" stop-color="#9333ea" stop-opacity="0.28"/><stop offset="100%" stop-color="#9333ea" stop-opacity="0"/></radialGradient></defs><path d="M0,0 L0,96 M0,0 L125,0 M0,0 L84,82 M0,34 Q36,30 44,0 M0,68 Q62,56 84,0" fill="none" stroke="rgba(226,232,240,0.44)" stroke-width="1.2"/><circle cx="672" cy="84" r="82" fill="url(#hw-moon)" class="mf-anim-twinkle-1"/><circle cx="672" cy="84" r="40" fill="#f3e8ff" opacity="0.88"/><g class="mf-anim-float"><path d="M618,74 C627,63 636,67 640,72 L643,64 L646,72 C650,67 659,63 668,74 C659,77 652,81 647,78 C644,82 642,82 639,78 C634,81 627,77 618,74 Z" fill="#1e0b36"/></g><g transform="translate(565,198)"><g class="mf-anim-flicker" style="transform-origin:0 0;"><ellipse cx="0" cy="0" rx="22" ry="16" fill="#ea580c" opacity="0.88"/><ellipse cx="0" cy="0" rx="12" ry="16" fill="#f97316" opacity="0.9"/><polygon points="-9,-4 -4,-4 -6.5,-9" fill="#fef08a"/><polygon points="4,-4 9,-4 6.5,-9" fill="#fef08a"/><path d="M-10,4 Q0,12 10,4 L6,8 Q0,11 -6,8 Z" fill="#fef08a"/></g></g>'
  };

  const SUBTITLE_COLOR_SWATCHES = [
    '#ffffff', '#f8fafc', '#fef08a', '#ffe066', '#fbbf24', '#fb923c',
    '#f87171', '#fda4af', '#f472b6', '#e879f9', '#c084fc', '#a78bfa',
    '#7dd3fc', '#60a5fa', '#34d399', '#a3e635', '#cbd5e1', '#94a3b8'
  ];

  const SUBTITLE_FONT_PRESETS = [
    { id: '', label: 'Mặc định', stack: 'inherit', gfont: '' },
    { id: 'Be Vietnam Pro', label: 'Be Vietnam Pro', stack: "'Be Vietnam Pro', sans-serif", gfont: 'Be+Vietnam+Pro:wght@500;600;700' },
    { id: 'Inter', label: 'Inter', stack: "'Inter', sans-serif", gfont: 'Inter:wght@500;600;700' },
    { id: 'Roboto', label: 'Roboto', stack: "'Roboto', sans-serif", gfont: 'Roboto:wght@500;700' },
    { id: 'Noto Serif', label: 'Noto Serif', stack: "'Noto Serif', serif", gfont: 'Noto+Serif:wght@500;700' },
    { id: 'Montserrat', label: 'Montserrat', stack: "'Montserrat', sans-serif", gfont: 'Montserrat:wght@500;600;700' },
    { id: 'Nunito', label: 'Nunito', stack: "'Nunito', sans-serif", gfont: 'Nunito:wght@600;700' },
    { id: 'JetBrains Mono', label: 'JetBrains Mono', stack: "'JetBrains Mono', monospace", gfont: 'JetBrains+Mono:wght@500;700' }
  ];

  const CUSTOM_FONTS_STORAGE_KEY = 'mf.customSubFonts';
  const CUSTOM_FONTS_IDB_NAME = 'ManiFlixFontDB';
  const CUSTOM_FONTS_IDB_STORE = 'fonts';
  const FONT_PROXY_ENDPOINT = 'https://phim.maniakov.bond/api/font-proxy';

  const THEME_PRESETS = [
    {
      id: 'noir_obsidian',
      name: 'Editorial Noir',
      dark: { accent: '#e5482e', accent2: '#f25a40', bg: '#0a0a0c', surface: '#121216' },
      light: { accent: '#d9381e', accent2: '#b91c1c', bg: '#f5f2eb', surface: '#ffffff' }
    },
    {
      id: 'noir_crimson',
      name: 'Noir Crimson',
      dark: { accent: '#f43f5e', accent2: '#fb7185', bg: '#0b080b', surface: '#151015' },
      light: { accent: '#e11d48', accent2: '#be123c', bg: '#fdf2f4', surface: '#ffffff' }
    },
    {
      id: 'noir_oled',
      name: 'Cinema OLED',
      dark: { accent: '#f97316', accent2: '#fb923c', bg: '#000000', surface: '#0a0a0c' },
      light: { accent: '#ea580c', accent2: '#c2410c', bg: '#fafaf9', surface: '#ffffff' }
    },
    {
      id: 'noir_matcha',
      name: 'Matcha Noir',
      dark: { accent: '#34d399', accent2: '#10b981', bg: '#090e0b', surface: '#111a14' },
      light: { accent: '#059669', accent2: '#047857', bg: '#f0f7f2', surface: '#ffffff' }
    },
    {
      id: 'noir_indigo',
      name: 'Midnight Noir',
      dark: { accent: '#6366f1', accent2: '#818cf8', bg: '#090b12', surface: '#111522' },
      light: { accent: '#4f46e5', accent2: '#4338ca', bg: '#f3f5fc', surface: '#ffffff' }
    },
    {
      id: 'noir_backrooms',
      name: 'Backrooms (Level 0)',
      dark: { accent: '#d4b84a', accent2: '#a1862a', bg: '#15130b', surface: '#1f1c11' },
      light: { accent: '#9e7614', accent2: '#7a5a0d', bg: '#e6dcad', surface: '#efe7c2' }
    }
  ];

  const LEGACY_THEME_PRESET_MAP = {
    crimson_violet: { id: 'noir_obsidian', mode: null },
    'apple-dark': { id: 'noir_obsidian', mode: 'dark' },
    netflix_oled: { id: 'noir_oled', mode: 'dark' },
    oled: { id: 'noir_oled', mode: 'dark' },
    midnight_indigo: { id: 'noir_indigo', mode: 'dark' },
    emerald_aurora: { id: 'noir_matcha', mode: 'dark' },
    cyber_rose: { id: 'noir_crimson', mode: 'dark' },
    pure_light: { id: 'noir_obsidian', mode: 'light' },
    'pure-light': { id: 'noir_obsidian', mode: 'light' }
  };

  const DEFAULT_THEME_PREFS = {
    themeMode: 'dark',
    presetId: 'noir_obsidian',
    accent: '#e5482e',
    accent2: '#f25a40',
    bg: '#0a0a0c',
    surface: '#121216'
  };

  function normalizeThemePrefs(rawPrefs) {
    const p = Object.assign({}, DEFAULT_THEME_PREFS, rawPrefs || {});
    const legacy = LEGACY_THEME_PRESET_MAP[p.presetId];
    if (legacy) {
      p.presetId = legacy.id;
      const mode = legacy.mode || (p.themeMode === 'light' ? 'light' : 'dark');
      p.themeMode = mode;
      const pr = THEME_PRESETS.find(x => x.id === legacy.id) || THEME_PRESETS[0];
      const pal = mode === 'light' ? pr.light : pr.dark;
      p.accent = pal.accent;
      p.accent2 = pal.accent2;
      p.bg = pal.bg;
      p.surface = pal.surface;
    } else if (p.presetId !== 'custom') {
      const pr = THEME_PRESETS.find(x => x.id === p.presetId);
      if (pr) {
        const mode = p.themeMode === 'light' ? 'light' : 'dark';
        p.themeMode = mode;
        const pal = mode === 'light' ? pr.light : pr.dark;
        p.accent = pal.accent;
        p.accent2 = pal.accent2;
        p.bg = pal.bg;
        p.surface = pal.surface;
      } else {
        p.presetId = 'noir_obsidian';
        p.themeMode = p.themeMode === 'light' ? 'light' : 'dark';
        const pal = p.themeMode === 'light' ? THEME_PRESETS[0].light : THEME_PRESETS[0].dark;
        Object.assign(p, pal);
      }
    }
    if (!p.accent2) p.accent2 = p.accent;
    return p;
  }

  const ACCENT_PRESETS = [
    { id: 'crimson', name: 'Đỏ', hex: '#FA2D48' },
    { id: 'amber', name: 'Cam', hex: '#FF6448' },
    { id: 'sky', name: 'Xanh dương', hex: '#0A84FF' },
    { id: 'violet', name: 'Tím', hex: '#5E5CE6' },
    { id: 'emerald', name: 'Xanh lá', hex: '#30D158' }
  ];

  const CATEGORIES = [
    { id: 'all', label: 'Tất cả' },
    { id: 'cat:phim-bo', label: 'Phim bộ' },
    { id: 'cat:phim-le', label: 'Phim lẻ' },
    { id: 'cat:hoat-hinh', label: 'Hoạt hình' },
    { id: 'cat:tv-shows', label: 'TV Shows' },
    { id: 'genre:hanh-dong', label: 'Hành động' },
    { id: 'genre:co-trang', label: 'Cổ trang' },
    { id: 'genre:tinh-cam', label: 'Tình cảm' },
    { id: 'genre:kinh-di', label: 'Kinh dị' },
    { id: 'genre:vien-tuong', label: 'Viễn tưởng' }
  ];

  const IMG_FALLBACK_SVG =
    'data:image/svg+xml;utf8,' +
    encodeURIComponent(
      '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 200 300"><rect width="200" height="300" fill="#18181c"/><rect x="64" y="114" width="72" height="52" rx="8" fill="none" stroke="#3f3f46" stroke-width="4"/><polygon points="92,130 116,140 92,150" fill="#52525b"/></svg>'
    );

  function svgIcon(name, size = 14) {
    const paths = {
      play: '<polygon points="6 3 20 12 6 21 6 3" fill="currentColor" stroke="none"/>',
      pause: '<rect x="6" y="4" width="4" height="16" rx="1" fill="currentColor" stroke="none"/><rect x="14" y="4" width="4" height="16" rx="1" fill="currentColor" stroke="none"/>',
      check: '<polyline points="20 6 9 17 4 12"/>',
      plus: '<line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/>',
      bookmark: '<path d="m19 21-7-4-7 4V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v16z"/>',
      eyeOff: '<path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/>',
      back: '<line x1="19" y1="12" x2="5" y2="12"/><polyline points="12 19 5 12 12 5"/>',
      forward: '<line x1="5" y1="12" x2="19" y2="12"/><polyline points="12 5 19 12 12 19"/>',
      chevLeft: '<polyline points="15 18 9 12 15 6"/>',
      chevRight: '<polyline points="9 18 15 12 9 6"/>',
      chevUp: '<polyline points="18 15 12 9 6 15"/>',
      chevDown: '<polyline points="6 9 12 15 18 9"/>',
      cloudUp: '<polyline points="16 16 12 12 8 16"/><line x1="12" y1="12" x2="12" y2="21"/><path d="M20.39 18.39A5 5 0 0 0 18 9h-1.26A8 8 0 1 0 3 16.3"/>',
      close: '<line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/>',
      prev: '<polygon points="19 20 9 12 19 4 19 20" fill="currentColor"/><line x1="5" y1="19" x2="5" y2="5"/>',
      next: '<polygon points="5 4 15 12 5 20 5 4" fill="currentColor"/><line x1="19" y1="5" x2="19" y2="19"/>',
      user: '<path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/>',
      info: '<circle cx="12" cy="12" r="10"/><line x1="12" y1="16" x2="12" y2="12"/><line x1="12" y1="8" x2="12.01" y2="8"/>',
      vol2: '<polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"/><path d="M15.54 8.46a5 5 0 0 1 0 7.07"/><path d="M19.07 4.93a10 10 0 0 1 0 14.14"/>',
      volX: '<polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"/><line x1="23" y1="9" x2="17" y2="15"/><line x1="17" y1="9" x2="23" y2="15"/>',
      replay10: '<path d="M3 12a9 9 0 1 0 3-6.7L3 8"/><path d="M3 3v5h5"/>',
      forward10: '<path d="M21 12a9 9 0 1 1-3-6.7L21 8"/><path d="M21 3v5h-5"/>',
      pip: '<rect x="3" y="5" width="18" height="14" rx="2"/><rect x="12" y="11" width="7" height="5" rx="1" fill="currentColor" stroke="none"/>',
      fullscreen: '<path d="M8 3H5a2 2 0 0 0-2 2v3"/><path d="M21 8V5a2 2 0 0 0-2-2h-3"/><path d="M3 16v3a2 2 0 0 0 2 2h3"/><path d="M16 21h3a2 2 0 0 0 2-2v-3"/>',
      unfullscreen: '<path d="M4 14h6v6"/><path d="M20 10h-6V4"/><path d="M14 10l7-7"/><path d="M3 21l7-7"/>',
      list: '<line x1="8" y1="6" x2="21" y2="6"/><line x1="8" y1="12" x2="21" y2="12"/><line x1="8" y1="18" x2="21" y2="18"/><line x1="3" y1="6" x2="3.01" y2="6"/><line x1="3" y1="12" x2="3.01" y2="12"/><line x1="3" y1="18" x2="3.01" y2="18"/>',
      refresh: '<polyline points="23 4 23 10 17 10"/><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"/>',
      subtitles: '<rect x="2" y="5" width="20" height="14" rx="2"/><line x1="6" y1="15" x2="10" y2="15"/><line x1="14" y1="15" x2="18" y2="15"/><line x1="6" y1="11" x2="14" y2="11"/>',
      gamepad: '<rect x="2" y="6" width="20" height="12" rx="5"/><line x1="6" y1="12" x2="10" y2="12"/><line x1="8" y1="10" x2="8" y2="14"/><circle cx="15" cy="11" r="1" fill="currentColor"/><circle cx="17" cy="13" r="1" fill="currentColor"/>',
      thumbsUp: '<path d="M7 10v12"/><path d="M15 5.88 14 10h5.83a2 2 0 0 1 1.92 2.56l-2.33 8A2 2 0 0 1 17.5 22H4a2 2 0 0 1-2-2v-8a2 2 0 0 1 2-2h2.76a2 2 0 0 0 1.79-1.11L12 2a3.13 3.13 0 0 1 3 3.88Z"/>',
      message: '<path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/>',
      shield: '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>',
      send: '<line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/>',
      trash: '<polyline points="3 6 5 6 21 6"/><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/>',
      external: '<path d="M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"/><polyline points="15 3 21 3 21 9"/><line x1="10" y1="14" x2="21" y2="3"/>',
      link2: '<path d="M9 17H7A5 5 0 0 1 7 7h2"/><path d="M15 7h2a5 5 0 1 1 0 10h-2"/><line x1="8" y1="12" x2="16" y2="12"/>',
      upload: '<path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/>',
      dice: '<rect x="3" y="3" width="18" height="18" rx="3"/><circle cx="8.5" cy="8.5" r="1" fill="currentColor"/><circle cx="15.5" cy="8.5" r="1" fill="currentColor"/><circle cx="12" cy="12" r="1" fill="currentColor"/><circle cx="8.5" cy="15.5" r="1" fill="currentColor"/><circle cx="15.5" cy="15.5" r="1" fill="currentColor"/>',
      bell: '<path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 0 1-3.46 0"/>',
      bellFill: '<path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9" fill="currentColor"/><path d="M13.73 21a2 2 0 0 1-3.46 0"/>',
      calendar: '<rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/>',
      youtube: '<path d="M22.54 6.42a2.78 2.78 0 0 0-1.94-2C18.88 4 12 4 12 4s-6.88 0-8.6.46a2.78 2.78 0 0 0-1.94 2A29 29 0 0 0 1 11.75a29 29 0 0 0 .46 5.33A2.78 2.78 0 0 0 3.4 19c1.72.46 8.6.46 8.6.46s6.88 0 8.6-.46a2.78 2.78 0 0 0 1.94-2 29 29 0 0 0 .46-5.25 29 29 0 0 0-.46-5.33z"/><polygon points="9.75 15.02 15.5 11.75 9.75 8.48 9.75 15.02" fill="currentColor" stroke="none"/>'
    };
    return `<svg viewBox="0 0 24 24" width="${size}" height="${size}" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink:0">${paths[name] || ''}</svg>`;
  }

  function formatServerLabel(rawName, idx) {
    const s = String(rawName || '').trim();
    if (/thuyết\s*minh|thuyet\s*minh/i.test(s)) return `Thuyết minh #${idx + 1}`;
    if (/lồng\s*tiếng|long\s*tieng/i.test(s)) return `Lồng tiếng #${idx + 1}`;
    if (/engsub|english/i.test(s)) return `Engsub #${idx + 1}`;
    if (/vietsub|phụ\s*đề|phu\s*de/i.test(s)) return `Vietsub #${idx + 1}`;
    return `Máy chủ #${idx + 1}`;
  }

  function safeJsonParse(raw, fallback) {
    try { return JSON.parse(raw); } catch { return fallback; }
  }

  const state = {
    tab: 'discover',
    detailSlug: null,
    detailLoading: false,
    detailError: '',
    detailData: null,
    detailFranchise: [],
    detailRelated: [],
    detailCommunity: { likes: 0, userLiked: false, comments: [] },
    detailCommentText: '',
    detailCommentAuthor: '',
    detailCommunityBusy: false,
    announcement: null,
    upcoming: {
      loading: false,
      loaded: false,
      error: '',
      data: { upcoming: [], updating: [], available: [], counts: { upcoming: 0, updating: 0, available: 0 } },
      homeTypeFilter: 'all',
      subTab: 'upcoming',
      typeFilter: 'all',
      sort: 'hype',
      reminders: safeJsonParse(localStorage.getItem('mf_upcoming_reminders_v1') || '[]', []),
      notifLog: safeJsonParse(localStorage.getItem('mf_upcoming_notif_log_v1') || '[]', []),
      modalItem: null,
      notifPopoverOpen: false
    },
    admin: {
      subTab: 'notify',
      loading: false,
      error: '',
      announcements: [],
      users: [],
      comments: [],
      reports: [],
      markers: [],
      system: null
    },
    selectedServerIdx: 0,
    franchiseExpanded: true,
    epFilter: '',
    settingsSubPage: 'main',
    librarySeg: 'history',
    category: 'all',
    heroIdx: 0,
    heroMovies: [],
    recommendedMovies: [],
    seriesMovies: [],
    singleMovies: [],
    animeMovies: [],
    seasonal: {
      enabled: localStorage.getItem(LS_SEASONAL_ENABLED) !== '0',
      server: null,
      movies: [],
      expanded: false,
      lastRandomSlug: ''
    },
    filteredMovies: [],
    discoverPage: 1,
    discoverHasMore: false,
    discoverLoadingMore: false,
    categoryPage: 1,
    categoryHasMore: false,
    categoryLoadingMore: false,
    searchQuery: '',
    searchResults: [],
    searchPage: 1,
    searchHasMore: false,
    searchLoadingMore: false,
    token: localStorage.getItem('mf.token') || '',
    user: null,
    history: safeJsonParse(localStorage.getItem('mf.history') || '[]', []),
    epProgress: safeJsonParse(localStorage.getItem('mf.epProgress') || '{}', {}),
    favorites: [],
    blocked: safeJsonParse(localStorage.getItem('mf.blocked') || '[]', []),
    prefs: normalizeThemePrefs(Object.assign({
      ambient: true,
      phoneCols: 3,
      autoCutAds: true,
      introSkip: 'button',
      autoNext: true,
      uiLang: 'vi',
      defaultSubLang: 'vi',
      langOnboarded: false,
      subColor: '#ffffff',
      subFont: ''
    }, safeJsonParse(localStorage.getItem('mf.prefs') || '{}', {}))),
    customSubFonts: safeJsonParse(localStorage.getItem(CUSTOM_FONTS_STORAGE_KEY) || '[]', []),
    desktop: { width: 1180, height: 760, fullscreen: false, maximized: false, layoutMode: 'desktop', monitorName: 'Primary', refreshRateHz: 60 },
    appInfo: { ok: true, os: 'windows', arch: 'x86_64', pkgFormat: 'exe', version: APP_VERSION, build: APP_BUILD },
    updateInfo: null,
    updateStatus: '',
    updateChecking: false,
    activeUpdateForce: false,
    monitor: {
      liveProbe: false,
      testing: false,
      timer: null,
      sysinfo: null,
      netStats: null,
      dlMbps: 0,
      ulMbps: 0,
      pingMs: 0,
      jitterMs: 0,
      dlSeries: [],
      ulSeries: [],
      pingSeries: [],
      serverCpuSeries: []
    }
  };

  let heroAutoTimer = null;
  let heroDirectBusy = false;
  const MOVIE_CACHE_TTL_MS = 90000;
  const MOVIE_CACHE_MAX = 60;
  const movieDetailCache = new Map();
  const movieDetailInflight = new Map();
  let prefetchTimer = null;
  let hlsScriptPromise = null;

  function loadHlsScript() {
    if (!hlsScriptPromise) {
      hlsScriptPromise = new Promise((resolve) => {
        const script = document.createElement('script');
        script.src = '/assets/hls.min.js';
        script.onload = () => resolve(window.Hls);
        script.onerror = () => {
          script.remove();
          hlsScriptPromise = null;
          resolve(null);
        };
        document.head.append(script);
      });
    }
    return hlsScriptPromise;
  }

  function fetchMovieDetailCached(slug) {
    if (!slug) return Promise.reject(new Error('Missing slug'));
    const now = Date.now();
    const cached = movieDetailCache.get(slug);
    if (cached && now - cached.ts < MOVIE_CACHE_TTL_MS) {
      return Promise.resolve(cached.data);
    }
    if (movieDetailInflight.has(slug)) {
      return movieDetailInflight.get(slug);
    }
    const req = api(`/api/movie/${encodeURIComponent(slug)}`, { timeoutMs: 18000 })
      .then(data => {
        if (movieDetailCache.size >= MOVIE_CACHE_MAX) {
          const oldest = movieDetailCache.keys().next().value;
          if (oldest) movieDetailCache.delete(oldest);
        }
        movieDetailCache.set(slug, { ts: Date.now(), data });
        return data;
      })
      .finally(() => {
        movieDetailInflight.delete(slug);
      });
    movieDetailInflight.set(slug, req);
    return req;
  }

  function schedulePrefetchMovie(slug) {
    if (!slug) return;
    const cached = movieDetailCache.get(slug);
    if (cached && Date.now() - cached.ts < MOVIE_CACHE_TTL_MS) return;
    if (movieDetailInflight.has(slug)) return;
    clearTimeout(prefetchTimer);
    prefetchTimer = setTimeout(() => {
      prefetchTimer = null;
      fetchMovieDetailCached(slug).catch(() => {});
    }, 160);
  }

  function cancelPrefetchMovie() {
    if (prefetchTimer) {
      clearTimeout(prefetchTimer);
      prefetchTimer = null;
    }
  }

  // Delegated broken-image fallback (poster_url -> thumb_url -> SVG placeholder)
  document.addEventListener(
    'error',
    (e) => {
      const img = e.target;
      if (!img || img.tagName !== 'IMG') return;
      const step = img.getAttribute('data-fb-step') || '0';
      const altSrc = img.getAttribute('data-fallback');
      if (step === '0' && altSrc && img.src !== altSrc) {
        img.setAttribute('data-fb-step', '1');
        img.src = altSrc;
      } else if (step !== '2') {
        img.setAttribute('data-fb-step', '2');
        img.src = IMG_FALLBACK_SVG;
      }
    },
    true
  );

  function savePrefs() {
    localStorage.setItem('mf.prefs', JSON.stringify(state.prefs));
    applyTheme();
  }

  function hexLuminance(hex) {
    const h = (hex || '#0a0a0c').replace('#', '');
    if (h.length !== 6) return 0;
    const r = parseInt(h.slice(0, 2), 16) / 255;
    const g = parseInt(h.slice(2, 4), 16) / 255;
    const b = parseInt(h.slice(4, 6), 16) / 255;
    return 0.2126 * r + 0.7152 * g + 0.0722 * b;
  }

  function accentInkForHex(hex) {
    return hexLuminance(hex) > 0.55 ? '#0a0a0c' : '#ffffff';
  }

  function hexToRgbStr(hex) {
    const h = String(hex || '#e5482e').replace('#', '');
    if (h.length !== 6) return '229, 72, 46';
    const r = parseInt(h.slice(0, 2), 16) || 0;
    const g = parseInt(h.slice(2, 4), 16) || 0;
    const b = parseInt(h.slice(4, 6), 16) || 0;
    return `${r}, ${g}, ${b}`;
  }

  function getActiveSeason() {
    if (!state.seasonal.enabled || !state.seasonal.server) return null;
    const raw = state.seasonal.server.activeSeason;
    return VALID_SEASONS.includes(raw) ? raw : null;
  }

  function getXmasPalette() {
    const eff = state.seasonal.server && (state.seasonal.server.effectiveChristmasPalette || state.seasonal.server.christmasPalette);
    return VALID_XMAS_PAL.includes(eff) ? eff : 'pine';
  }

  function getAnnualEdition() {
    const ed = state.seasonal.server && Number(state.seasonal.server.annualEdition);
    return Number.isInteger(ed) && ed >= 0 && ed <= 2 ? ed : 0;
  }

  function getActiveSeasonAccent() {
    const season = getActiveSeason();
    if (!season) return null;
    if (season === 'christmas') {
      return SEASON_ACCENTS.christmas[getXmasPalette()] || SEASON_ACCENTS.christmas.pine;
    }
    const list = SEASON_ACCENTS[season];
    if (!Array.isArray(list) || !list.length) return null;
    return list[getAnnualEdition()] || list[0];
  }

  function resolvedPalette() {
    const p = state.prefs;
    let isLight = p.themeMode === 'light';
    if (p.themeMode === 'system') {
      isLight = !!(window.matchMedia && window.matchMedia('(prefers-color-scheme: light)').matches);
    } else if (p.presetId === 'custom' || p.themeMode === 'custom') {
      isLight = hexLuminance(p.bg) > 0.55;
    }

    let base;
    if (p.presetId !== 'custom') {
      const legacy = LEGACY_THEME_PRESET_MAP[p.presetId];
      const pid = legacy ? legacy.id : p.presetId;
      const pr = THEME_PRESETS.find(x => x.id === pid) || THEME_PRESETS[0];
      const pol = isLight ? pr.light : pr.dark;
      base = {
        presetId: pr.id,
        presetName: pr.name,
        bg: pol.bg,
        surface: pol.surface,
        accent: pol.accent,
        accent2: pol.accent2,
        accentInk: accentInkForHex(pol.accent),
        isLight
      };
    } else {
      const accent = p.accent || '#e5482e';
      const accent2 = p.accent2 || accent;
      const bg = p.bg || (isLight ? '#f5f2eb' : '#0a0a0c');
      const surface = p.surface || (isLight ? '#ffffff' : '#121216');
      base = {
        presetId: 'custom',
        presetName: 'Tuỳ chỉnh',
        bg,
        surface,
        accent,
        accent2,
        accentInk: accentInkForHex(accent),
        isLight: hexLuminance(bg) > 0.55
      };
    }

    const activeSeason = getActiveSeason();
    const sAcc = getActiveSeasonAccent();
    if (activeSeason && sAcc) {
      return Object.assign({}, base, {
        accent: sAcc.accent,
        accent2: sAcc.accent2,
        accentInk: accentInkForHex(sAcc.accent),
        seasonalGold: sAcc.gold,
        activeSeason
      });
    }
    return base;
  }

  function applyTheme() {
    const pal = resolvedPalette();
    const rootEl = document.documentElement;
    const root = rootEl.style;
    root.setProperty('--accent', pal.accent);
    root.setProperty('--accent2', pal.accent2);
    root.setProperty('--accent-ink', pal.accentInk);
    root.setProperty('--accent-rgb', hexToRgbStr(pal.accent));
    root.setProperty('--seasonal-gold', pal.seasonalGold || '#fbbf24');
    root.setProperty('--bg', pal.bg);
    root.setProperty('--surface', pal.surface);
    root.setProperty('--text-primary', pal.isLight ? '#16161C' : '#F5F5F7');
    root.setProperty('--text-secondary', pal.isLight ? '#5C5C69' : '#A4A4AD');
    root.setProperty('--card-fill', pal.isLight ? 'rgba(0,0,0,0.045)' : 'rgba(255,255,255,0.065)');
    root.setProperty('--card-stroke', pal.isLight ? 'rgba(0,0,0,0.10)' : 'rgba(255,255,255,0.11)');
    root.setProperty('--sidebar-bg', pal.isLight ? 'rgba(244,242,235,0.92)' : 'rgba(16,16,20,0.90)');
    root.setProperty('--phone-cols', String(state.prefs.phoneCols || 3));
    if (pal.activeSeason) {
      rootEl.setAttribute('data-mf-season', pal.activeSeason);
      rootEl.setAttribute('data-mf-edition', String(getAnnualEdition()));
      if (pal.activeSeason === 'christmas') rootEl.setAttribute('data-mf-xmas', getXmasPalette());
      else rootEl.removeAttribute('data-mf-xmas');
    } else {
      rootEl.removeAttribute('data-mf-season');
      rootEl.removeAttribute('data-mf-edition');
      rootEl.removeAttribute('data-mf-xmas');
    }
    const amb = document.getElementById('ambientBackdrop');
    if (amb) amb.style.display = state.prefs.ambient ? 'block' : 'none';
    applySubtitleStyle();
  }

  function normalizeSubHexColor(raw, fallback = '#ffffff') {
    const s = String(raw || '').trim();
    const m = /^#?([0-9a-fA-F]{6})$/.exec(s);
    return m ? `#${m[1].toLowerCase()}` : fallback;
  }

  function saveCustomSubFonts() {
    localStorage.setItem(CUSTOM_FONTS_STORAGE_KEY, JSON.stringify(state.customSubFonts || []));
  }

  function openFontDb() {
    return new Promise((resolve, reject) => {
      if (typeof indexedDB === 'undefined') {
        reject(new Error('IndexedDB unavailable'));
        return;
      }
      const req = indexedDB.open(CUSTOM_FONTS_IDB_NAME, 1);
      req.onupgradeneeded = () => {
        const db = req.result;
        if (!db.objectStoreNames.contains(CUSTOM_FONTS_IDB_STORE)) {
          db.createObjectStore(CUSTOM_FONTS_IDB_STORE, { keyPath: 'id' });
        }
      };
      req.onsuccess = () => resolve(req.result);
      req.onerror = () => reject(req.error || new Error('IndexedDB error'));
    });
  }

  async function idbPutFont(record) {
    const db = await openFontDb();
    return new Promise((resolve, reject) => {
      const tx = db.transaction(CUSTOM_FONTS_IDB_STORE, 'readwrite');
      tx.objectStore(CUSTOM_FONTS_IDB_STORE).put(record);
      tx.oncomplete = () => { db.close(); resolve(); };
      tx.onerror = () => { db.close(); reject(tx.error || new Error('IndexedDB write failed')); };
    });
  }

  async function idbGetFont(id) {
    const db = await openFontDb();
    return new Promise((resolve, reject) => {
      const tx = db.transaction(CUSTOM_FONTS_IDB_STORE, 'readonly');
      const req = tx.objectStore(CUSTOM_FONTS_IDB_STORE).get(id);
      req.onsuccess = () => { db.close(); resolve(req.result || null); };
      req.onerror = () => { db.close(); reject(req.error || new Error('IndexedDB read failed')); };
    });
  }

  async function idbDeleteFont(id) {
    try {
      const db = await openFontDb();
      await new Promise((resolve) => {
        const tx = db.transaction(CUSTOM_FONTS_IDB_STORE, 'readwrite');
        tx.objectStore(CUSTOM_FONTS_IDB_STORE).delete(id);
        tx.oncomplete = () => { db.close(); resolve(); };
        tx.onerror = () => { db.close(); resolve(); };
      });
    } catch {}
  }

  function ensureBuiltInSubFontLoaded(fontId) {
    const preset = SUBTITLE_FONT_PRESETS.find(f => f.id === fontId);
    if (!preset || !preset.gfont) return;
    const linkId = 'mfSubPresetFont_' + preset.id.replace(/[^a-zA-Z0-9_-]/g, '_');
    if (document.getElementById(linkId)) return;
    const link = document.createElement('link');
    link.id = linkId;
    link.rel = 'stylesheet';
    link.href = `https://fonts.googleapis.com/css2?family=${preset.gfont}&display=swap`;
    document.head.appendChild(link);
  }

  function getSubtitleFontCss(fontId) {
    const val = String(fontId || '').trim();
    if (!val) return 'inherit';
    const preset = SUBTITLE_FONT_PRESETS.find(f => f.id === val);
    if (preset) return preset.stack;
    const custom = (state.customSubFonts || []).find(f => f.id === val || f.family === val);
    const family = (custom ? custom.family : val).replace(/['"\\]/g, '');
    return family ? `'${family}', sans-serif` : 'inherit';
  }

  function applySubtitleStyle() {
    const color = normalizeSubHexColor(state.prefs.subColor, '#ffffff');
    state.prefs.subColor = color;
    const fontId = String(state.prefs.subFont || '').trim();
    if (fontId) ensureBuiltInSubFontLoaded(fontId);
    const fontCss = getSubtitleFontCss(fontId);
    const root = document.documentElement.style;
    root.setProperty('--mf-sub-color', color);
    root.setProperty('--mf-sub-font', fontCss);

    let styleEl = document.getElementById('mfSubCueDynamicStyle');
    if (!styleEl) {
      styleEl = document.createElement('style');
      styleEl.id = 'mfSubCueDynamicStyle';
      document.head.appendChild(styleEl);
    }
    styleEl.textContent =
      `.player-stage video::cue { color: ${color} !important; font-family: ${fontCss} !important; }\n` +
      `.player-sub-line { color: ${color} !important; font-family: ${fontCss} !important; }`;
  }

  function injectCustomFontCss(id, cssText) {
    const styleId = `mfCustomFontCss_${id}`;
    let el = document.getElementById(styleId);
    if (!el) {
      el = document.createElement('style');
      el.id = styleId;
      document.head.appendChild(el);
    }
    el.textContent = cssText;
  }

  async function registerFontFaceFromSource(family, source) {
    const face = new FontFace(family, source);
    const loaded = await face.load();
    document.fonts.add(loaded);
    return loaded;
  }

  async function importSubFontFromUrl(rawUrl) {
    const trimmed = String(rawUrl || '').trim();
    if (!/^https?:\/\/\S+$/i.test(trimmed)) {
      throw new Error('Link font phải bắt đầu bằng http:// hoặc https://');
    }
    const proxyEndpoint = `${FONT_PROXY_ENDPOINT}?mode=web&url=${encodeURIComponent(trimmed)}`;
    let resp;
    try {
      resp = await fetch(proxyEndpoint, { cache: 'no-store' });
    } catch {
      resp = await fetch(`/api/font-proxy?mode=web&url=${encodeURIComponent(trimmed)}`, { cache: 'no-store' });
    }
    if (!resp.ok) {
      throw new Error(`Không tải được font (HTTP ${resp.status})`);
    }
    const ct = String(resp.headers.get('content-type') || '').toLowerCase();
    const id = 'cf_' + Date.now().toString(36) + '_' + Math.random().toString(36).slice(2, 6);
    let displayName = '';
    let family = '';

    if (ct.includes('application/json')) {
      const payload = await resp.json();
      if (!payload || payload.ok === false) {
        throw new Error(payload?.error || 'Không thể nạp font từ URL này');
      }
      const rawFamily = String(payload.family || '').trim().replace(/['"\\]/g, '');
      if (payload.kind === 'css' && payload.css) {
        family = rawFamily || `CustomFont_${id}`;
        displayName = rawFamily || 'Custom Web Font';
        injectCustomFontCss(id, String(payload.css));
        state.customSubFonts = [
          ...(state.customSubFonts || []).filter(f => f.sourceUrl !== trimmed),
          { id, name: displayName, family, sourceType: 'url', kind: 'css', sourceUrl: trimmed, css: String(payload.css), createdAt: Date.now() }
        ];
      } else if (payload.proxyUrl) {
        family = `MF_${id}`;
        displayName = rawFamily || trimmed.split('/').pop()?.split('?')[0] || 'Custom Font';
        await registerFontFaceFromSource(family, `url("${String(payload.proxyUrl).replace(/"/g, '\\"')}")`);
        state.customSubFonts = [
          ...(state.customSubFonts || []).filter(f => f.sourceUrl !== trimmed),
          { id, name: displayName, family, sourceType: 'url', kind: 'binary', sourceUrl: trimmed, proxyUrl: String(payload.proxyUrl), createdAt: Date.now() }
        ];
      } else {
        throw new Error('Phản hồi font không hợp lệ');
      }
    } else if (ct.includes('text/css')) {
      const cssText = await resp.text();
      const famMatch = /font-family:\s*['"]?([^'";]+)['"]?/i.exec(cssText);
      family = (famMatch ? famMatch[1] : `CustomFont_${id}`).trim().replace(/['"\\]/g, '');
      displayName = family;
      injectCustomFontCss(id, cssText);
      state.customSubFonts = [
        ...(state.customSubFonts || []).filter(f => f.sourceUrl !== trimmed),
        { id, name: displayName, family, sourceType: 'url', kind: 'css', sourceUrl: trimmed, css: cssText, createdAt: Date.now() }
      ];
    } else {
      const buf = await resp.arrayBuffer();
      const baseName = (trimmed.split('/').pop() || 'Custom Font').split('?')[0].replace(/\.[^.]+$/, '') || 'Custom Font';
      family = `MF_${id}`;
      displayName = baseName;
      await registerFontFaceFromSource(family, buf);
      await idbPutFont({ id, buffer: buf, fileName: displayName });
      state.customSubFonts = [
        ...(state.customSubFonts || []).filter(f => f.sourceUrl !== trimmed),
        { id, name: displayName, family, sourceType: 'url', kind: 'binary', sourceUrl: trimmed, createdAt: Date.now() }
      ];
    }

    saveCustomSubFonts();
    state.prefs.subFont = id;
    savePrefs();
    return displayName;
  }

  async function importSubFontFromFile(file) {
    if (!file) throw new Error('Chưa chọn file font');
    const buf = await file.arrayBuffer();
    if (!buf || !buf.byteLength) throw new Error('File font rỗng');
    const id = 'cf_' + Date.now().toString(36) + '_' + Math.random().toString(36).slice(2, 6);
    const cleanName = String(file.name || 'Custom Font').replace(/\.[^.]+$/, '').trim() || 'Custom Font';
    const family = `MF_${id}`;
    await registerFontFaceFromSource(family, buf);
    await idbPutFont({ id, buffer: buf, mimeType: file.type || '', fileName: file.name || cleanName });
    state.customSubFonts = [
      ...(state.customSubFonts || []),
      { id, name: cleanName, family, sourceType: 'file', fileName: file.name || '', createdAt: Date.now() }
    ];
    saveCustomSubFonts();
    state.prefs.subFont = id;
    savePrefs();
    return cleanName;
  }

  async function deleteCustomSubFont(fontId) {
    const list = state.customSubFonts || [];
    state.customSubFonts = list.filter(f => f.id !== fontId);
    saveCustomSubFonts();
    const styleEl = document.getElementById(`mfCustomFontCss_${fontId}`);
    if (styleEl) styleEl.remove();
    await idbDeleteFont(fontId);
    if (state.prefs.subFont === fontId) {
      state.prefs.subFont = '';
      savePrefs();
    } else {
      applySubtitleStyle();
    }
  }

  async function restoreSavedCustomFonts() {
    const list = state.customSubFonts || [];
    if (!list.length) return;
    for (const item of list) {
      try {
        if (item.sourceType === 'file') {
          const rec = await idbGetFont(item.id);
          if (rec && rec.buffer) {
            await registerFontFaceFromSource(item.family, rec.buffer);
          }
        } else if (item.sourceType === 'url') {
          if (item.kind === 'css' && item.css) {
            injectCustomFontCss(item.id, item.css);
          } else if (item.proxyUrl) {
            await registerFontFaceFromSource(item.family, `url("${String(item.proxyUrl).replace(/"/g, '\\"')}")`);
          } else {
            const rec = await idbGetFont(item.id);
            if (rec && rec.buffer) {
              await registerFontFaceFromSource(item.family, rec.buffer);
            }
          }
        }
      } catch {}
    }
    applySubtitleStyle();
  }

  function buildSubtitleStyleMarkup(prefix, includePreview = true) {
    const activeColor = normalizeSubHexColor(state.prefs.subColor, '#ffffff');
    const activeFont = String(state.prefs.subFont || '').trim();
    const customFonts = state.customSubFonts || [];
    const isCustomSelected = customFonts.some(f => f.id === activeFont);

    return `
      <div class="sub-style-hdr">
        <span style="font-size:12.5px;font-weight:700">${tr('Màu chữ phụ đề', 'Subtitle Color')}</span>
        <span class="s-sub" id="${prefix}SubColorHex">${esc(activeColor.toUpperCase())}</span>
      </div>
      <div class="sub-color-swatches">
        ${SUBTITLE_COLOR_SWATCHES.map(hex => `
          <button type="button" class="sub-color-swatch ${activeColor === hex ? 'active' : ''}" data-sub-swatch="${hex}" style="background:${hex}" title="${hex}" aria-label="${hex}"></button>
        `).join('')}
        <label class="sub-color-picker-wrap" title="${tr('Chọn màu tự do', 'Custom color')}">
          <input type="color" class="sub-color-picker-input" id="${prefix}SubColorPicker" value="${esc(activeColor)}" aria-label="${tr('Chọn màu phụ đề tự do', 'Custom subtitle color')}" />
          <span>${tr('Tuỳ chọn', 'Custom')}</span>
        </label>
      </div>
      <div class="sub-style-hdr" style="margin-top:4px">
        <span style="font-size:12.5px;font-weight:700">${tr('Font chữ phụ đề', 'Subtitle Font')}</span>
      </div>
      <div class="sub-font-controls">
        <select id="${prefix}SelSubFont">
          ${SUBTITLE_FONT_PRESETS.map(f => `<option value="${esc(f.id)}" ${activeFont === f.id ? 'selected' : ''}>${esc(f.label)}</option>`).join('')}
          ${customFonts.map(cf => `<option value="${esc(cf.id)}" ${activeFont === cf.id ? 'selected' : ''}>${esc(cf.name)} (${cf.sourceType === 'file' ? 'File' : 'URL'})</option>`).join('')}
        </select>
        <button type="button" class="sub-icon-btn" id="${prefix}BtnFontMenu" title="${tr('Thêm font từ URL hoặc file', 'Import font from URL or file')}" aria-label="${tr('Thêm font', 'Add font')}">
          ${svgIcon('link2', 14)}
        </button>
        ${isCustomSelected ? `<button type="button" class="sub-icon-btn" id="${prefix}BtnDelCustomFont" title="${tr('Xoá font tuỳ chỉnh này', 'Remove custom font')}">${svgIcon('trash', 13)}</button>` : ''}
        <input type="file" id="${prefix}InputFontFile" class="hidden" accept=".ttf,.otf,.woff,.woff2,.eot,.ttc,.dfont,.svg" />
      </div>
      <div class="sub-font-menu hidden" id="${prefix}SubFontMenu">
        <div class="sub-font-menu-actions">
          <button type="button" class="tb-btn" id="${prefix}BtnFontOptUrl">${svgIcon('link2', 13)}<span>Dán link URL</span></button>
          <button type="button" class="tb-btn" id="${prefix}BtnFontOptFile">${svgIcon('upload', 13)}<span>Tải file font</span></button>
        </div>
        <div class="sub-font-url-box hidden" id="${prefix}SubFontUrlBox">
          <input type="url" class="sub-font-url-input" id="${prefix}InputFontUrl" placeholder="https://fonts.googleapis.com/... hoặc link .woff2/.ttf" />
          <button type="button" class="btn-accent" style="padding:7px 12px;font-size:12px" id="${prefix}BtnApplyFontUrl">Tải</button>
        </div>
      </div>
      ${includePreview ? `
      <div class="sub-preview-box">
        <span class="sub-preview-text" id="${prefix}SubPreviewText">Phụ đề xem thử • Subtitle Preview 123</span>
      </div>` : ''}
    `;
  }

  function bindSubtitleStyleControls(container, prefix, onChangeCallback) {
    if (!container) return;
    const refresh = () => {
      applySubtitleStyle();
      const hexLbl = container.querySelector(`#${prefix}SubColorHex`);
      if (hexLbl) hexLbl.textContent = normalizeSubHexColor(state.prefs.subColor, '#ffffff').toUpperCase();
      const picker = container.querySelector(`#${prefix}SubColorPicker`);
      if (picker && document.activeElement !== picker) {
        picker.value = normalizeSubHexColor(state.prefs.subColor, '#ffffff');
      }
      container.querySelectorAll('[data-sub-swatch]').forEach(btn => {
        btn.classList.toggle('active', btn.dataset.subSwatch === state.prefs.subColor);
      });
      if (onChangeCallback) onChangeCallback();
    };

    container.querySelectorAll('[data-sub-swatch]').forEach(btn => {
      btn.onclick = (e) => {
        e.stopPropagation();
        state.prefs.subColor = normalizeSubHexColor(btn.dataset.subSwatch, '#ffffff');
        savePrefs();
        refresh();
      };
    });

    const picker = container.querySelector(`#${prefix}SubColorPicker`);
    if (picker) {
      picker.oninput = (e) => {
        e.stopPropagation();
        state.prefs.subColor = normalizeSubHexColor(picker.value, '#ffffff');
        savePrefs();
        refresh();
      };
      picker.onchange = () => {
        state.prefs.subColor = normalizeSubHexColor(picker.value, '#ffffff');
        savePrefs();
        refresh();
      };
    }

    const selFont = container.querySelector(`#${prefix}SelSubFont`);
    if (selFont) {
      selFont.onchange = () => {
        state.prefs.subFont = selFont.value;
        savePrefs();
        refresh();
        if (prefix === 'settings') render();
      };
    }

    const btnDel = container.querySelector(`#${prefix}BtnDelCustomFont`);
    if (btnDel) {
      btnDel.onclick = async (e) => {
        e.stopPropagation();
        await deleteCustomSubFont(state.prefs.subFont);
        toast('Đã xoá font phụ đề');
        if (onChangeCallback) onChangeCallback(true);
        if (prefix === 'settings') render();
      };
    }

    const btnMenu = container.querySelector(`#${prefix}BtnFontMenu`);
    const fontMenu = container.querySelector(`#${prefix}SubFontMenu`);
    const btnOptUrl = container.querySelector(`#${prefix}BtnFontOptUrl`);
    const btnOptFile = container.querySelector(`#${prefix}BtnFontOptFile`);
    const urlBox = container.querySelector(`#${prefix}SubFontUrlBox`);
    const inpUrl = container.querySelector(`#${prefix}InputFontUrl`);
    const btnApplyUrl = container.querySelector(`#${prefix}BtnApplyFontUrl`);
    const inpFile = container.querySelector(`#${prefix}InputFontFile`);

    if (btnMenu && fontMenu) {
      btnMenu.onclick = (e) => {
        e.stopPropagation();
        const open = fontMenu.classList.toggle('hidden');
        btnMenu.classList.toggle('active', !open);
      };
    }
    if (btnOptUrl && urlBox) {
      btnOptUrl.onclick = (e) => {
        e.stopPropagation();
        urlBox.classList.remove('hidden');
        if (inpUrl) inpUrl.focus();
      };
    }
    if (btnOptFile && inpFile) {
      btnOptFile.onclick = (e) => {
        e.stopPropagation();
        inpFile.value = '';
        inpFile.click();
      };
    }
    if (inpFile) {
      inpFile.onchange = async () => {
        const file = inpFile.files && inpFile.files[0];
        if (!file) return;
        try {
          const name = await importSubFontFromFile(file);
          toast(`Đã nạp font: ${name}`);
          if (onChangeCallback) onChangeCallback(true);
          if (prefix === 'settings') render();
        } catch (err) {
          toast(err?.message || 'Không thể nạp file font này');
        }
      };
    }
    const submitUrl = async () => {
      if (!inpUrl || !btnApplyUrl) return;
      const val = inpUrl.value.trim();
      if (!val) { toast('Vui lòng dán link URL font'); return; }
      btnApplyUrl.disabled = true;
      btnApplyUrl.textContent = '...';
      try {
        const name = await importSubFontFromUrl(val);
        toast(`Đã nạp font: ${name}`);
        if (onChangeCallback) onChangeCallback(true);
        if (prefix === 'settings') render();
      } catch (err) {
        toast(err?.message || 'Không thể tải font từ URL');
      } finally {
        btnApplyUrl.disabled = false;
        btnApplyUrl.textContent = 'Tải';
      }
    };
    if (btnApplyUrl) btnApplyUrl.onclick = (e) => { e.stopPropagation(); submitUrl(); };
    if (inpUrl) {
      inpUrl.onkeydown = (e) => {
        e.stopPropagation();
        if (e.key === 'Enter') { e.preventDefault(); submitUrl(); }
      };
    }
  }

  function applyServerTheme(tc) {
    if (!tc || typeof tc !== 'object') return;
    const rawPid = String(tc.presetId || '').trim();
    const legacy = LEGACY_THEME_PRESET_MAP[rawPid];
    const mappedPid = legacy ? legacy.id : rawPid;
    const preset = THEME_PRESETS.find(x => x.id === mappedPid);
    const inferredLight = legacy?.mode === 'light'
      ? true
      : (legacy?.mode === 'dark' ? false : (tc.bg ? hexLuminance(tc.bg) > 0.55 : false));

    if (preset) {
      const pol = inferredLight ? preset.light : preset.dark;
      state.prefs.presetId = preset.id;
      state.prefs.themeMode = inferredLight ? 'light' : 'dark';
      state.prefs.accent = tc.accent && !legacy ? tc.accent : pol.accent;
      state.prefs.accent2 = tc.accent2 && !legacy ? tc.accent2 : pol.accent2;
      state.prefs.bg = tc.bg && !legacy ? tc.bg : pol.bg;
      state.prefs.surface = tc.surface && !legacy ? tc.surface : pol.surface;
    } else {
      state.prefs.presetId = 'custom';
      state.prefs.themeMode = inferredLight ? 'light' : 'dark';
      if (tc.accent) state.prefs.accent = tc.accent;
      if (tc.accent2 || tc.accent) state.prefs.accent2 = tc.accent2 || tc.accent;
      if (tc.bg) state.prefs.bg = tc.bg;
      if (tc.surface) state.prefs.surface = tc.surface;
    }
    savePrefs();
  }

  function resolveImg(raw) {
    if (!raw) return '';
    let s = String(raw).trim();
    if (!s) return '';
    if (s.startsWith('http://') || s.startsWith('https://')) return s;
    if (s.startsWith('//')) return 'https:' + s;
    if (s.startsWith('/')) s = s.slice(1);
    if (s.startsWith('upload/') || s.startsWith('uploads/') || s.includes('/')) {
      return 'https://phimimg.com/' + s;
    }
    return 'https://phimimg.com/upload/vod/' + s;
  }

  function esc(str) {
    return String(str ?? '').replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]));
  }

  function formatTime(sec) {
    if (!Number.isFinite(sec) || sec < 0) return '0:00';
    const total = Math.floor(sec);
    const h = Math.floor(total / 3600);
    const m = Math.floor((total % 3600) / 60);
    const s = total % 60;
    const pad = n => String(n).padStart(2, '0');
    return h > 0 ? `${h}:${pad(m)}:${pad(s)}` : `${m}:${pad(s)}`;
  }

  function toast(msg) {
    const el = document.getElementById('toastBanner');
    el.textContent = msg;
    el.classList.remove('hidden');
    clearTimeout(toast._t);
    toast._t = setTimeout(() => el.classList.add('hidden'), 2400);
  }

  async function api(path, opts = {}) {
    const fetchOpts = Object.assign({}, opts);
    const timeoutMs = Number(fetchOpts.timeoutMs);
    delete fetchOpts.timeoutMs;
    const headers = Object.assign({ 'Accept': 'application/json' }, fetchOpts.headers || {});
    if (state.token) headers['Authorization'] = 'Bearer ' + state.token;
    if (fetchOpts.json !== undefined) {
      headers['Content-Type'] = 'application/json';
      fetchOpts.body = JSON.stringify(fetchOpts.json);
      delete fetchOpts.json;
    }

    let timeoutTimer = null;
    if (!fetchOpts.signal && Number.isFinite(timeoutMs) && timeoutMs > 0) {
      if (typeof AbortSignal !== 'undefined' && typeof AbortSignal.timeout === 'function') {
        fetchOpts.signal = AbortSignal.timeout(timeoutMs);
      } else if (typeof AbortController !== 'undefined') {
        const ac = new AbortController();
        timeoutTimer = setTimeout(() => ac.abort(), timeoutMs);
        fetchOpts.signal = ac.signal;
      }
    }

    try {
      const res = await fetch(path, Object.assign({}, fetchOpts, { headers }));
      if (!res.ok) {
        const txt = await res.text();
        throw new Error(`HTTP ${res.status}: ${txt.slice(0, 120)}`);
      }
      return await res.json();
    } finally {
      if (timeoutTimer) clearTimeout(timeoutTimer);
    }
  }

  function isDesktopLayout() {
    return window.innerWidth > 700 || state.desktop.maximized || state.desktop.fullscreen;
  }

  function syncDesktopChrome() {
    const shell = document.getElementById('appShell');
    shell.classList.toggle('desktop-mode', isDesktopLayout());

    const btnFs = document.getElementById('btnFullscreen');
    if (btnFs) btnFs.classList.toggle('active', !!state.desktop.fullscreen);

    const pFsBtn = document.getElementById('btnPlayerFullscreen');
    if (pFsBtn) {
      pFsBtn.innerHTML = svgIcon(state.desktop.fullscreen ? 'unfullscreen' : 'fullscreen', 15);
      pFsBtn.classList.toggle('active', !!state.desktop.fullscreen);
    }
  }

  window.__maniflixDesktopState = (snap) => {
    const wasDesk = isDesktopLayout();
    state.desktop = Object.assign({}, state.desktop, snap);
    syncDesktopChrome();
    if (wasDesk !== isDesktopLayout() && (state.detailSlug || state.tab === 'settings')) {
      render();
    }
  };

  async function windowOp(op) {
    try {
      const snap = await api(`/__desktop/window?op=${encodeURIComponent(op)}`);
      window.__maniflixDesktopState(snap);
    } catch {
      toast('Không thể đổi trạng thái cửa sổ');
    }
  }

  function setAmbientUrl() {
    // Ambient backdrop uses lightweight GPU radial gradients (zero blur-image decode)
  }

  function isBlocked(slug) {
    return state.blocked.some(b => b.slug === slug);
  }
  function isFavorite(slug) {
    return state.favorites.some(f => f.slug === slug);
  }

  function recordEpisodeProgress(slug, epIndex, t, dur) {
    if (!slug || !Number.isFinite(t) || t <= 0) return;
    if (!state.epProgress[slug]) state.epProgress[slug] = {};
    state.epProgress[slug][String(epIndex)] = {
      t: Math.round(t),
      d: Number.isFinite(dur) && dur > 0 ? Math.round(dur) : 0
    };
    localStorage.setItem('mf.epProgress', JSON.stringify(state.epProgress));
  }

  function getEpisodeProgressPct(slug, epIndex) {
    const rec = state.epProgress[slug]?.[String(epIndex)];
    if (rec && rec.d > 1) return Math.min(100, Math.round((rec.t / rec.d) * 100));
    const h = state.history.find(x => x.slug === slug && x.episodeIndex === epIndex);
    if (h && h.duration > 1) return Math.min(100, Math.round(((h.currentTime || 0) / h.duration) * 100));
    return 0;
  }

  function isAdminUser(user) {
    if (!user || typeof user !== 'object') return false;
    return Boolean(user.isAdmin === true || user.isSuperAdmin === true || String(user.username || '').trim().toLowerCase() === 'maniakov');
  }

  function formatTimeAgo(timestamp) {
    if (!timestamp) return 'vừa xong';
    const ms = timestamp > 1e12 ? timestamp : timestamp * 1000;
    const diff = Math.max(0, Math.floor((Date.now() - ms) / 1000));
    if (diff < 60) return 'vừa xong';
    if (diff < 3600) return `${Math.floor(diff / 60)} phút trước`;
    if (diff < 86400) return `${Math.floor(diff / 3600)} giờ trước`;
    return `${Math.floor(diff / 86400)} ngày trước`;
  }

  function renderAnnouncementToast() {
    const el = document.getElementById('announcementToast');
    if (!el) return;
    const ann = state.announcement;
    if (!ann || !ann.id || !ann.message) {
      el.classList.add('hidden');
      el.innerHTML = '';
      return;
    }
    const lvl = String(ann.level || 'info').toLowerCase();
    const clr = lvl === 'warn' ? '#f59e0b' : (lvl === 'important' ? '#e5482e' : (lvl === 'maintenance' ? '#a855f7' : '#3b82f6'));
    el.style.setProperty('--ann-color', clr);
    const title = ann.title ? String(ann.title).trim() : 'THÔNG BÁO';
    const link = ann.linkUrl && /^https?:\/\//i.test(String(ann.linkUrl).trim()) ? String(ann.linkUrl).trim() : '';
    el.innerHTML = `
      <span class="ann-badge">!</span>
      <div class="ann-body">
        <div class="ann-title">${esc(title)}</div>
        <div class="ann-msg">${esc(ann.message)}</div>
        ${link ? `<button type="button" class="ann-link" id="btnAnnOpenLink"><span>Xem chi tiết</span>${svgIcon('external', 11)}</button>` : ''}
      </div>
      <button type="button" class="ann-close" id="btnAnnDismiss" aria-label="Đóng thông báo" title="Đóng">✕</button>
    `;
    el.classList.remove('hidden');

    const closeBtn = document.getElementById('btnAnnDismiss');
    if (closeBtn) {
      closeBtn.onclick = () => {
        try { localStorage.setItem('mf_dismissed_notice_id', String(ann.id)); } catch {}
        state.announcement = null;
        renderAnnouncementToast();
      };
    }
    const linkBtn = document.getElementById('btnAnnOpenLink');
    if (linkBtn && link) {
      linkBtn.onclick = () => {
        if (link.startsWith('https://github.com/Maniakov132414/') || link.startsWith('https://phim.maniakov.bond/')) {
          api(`/__desktop/open-url?url=${encodeURIComponent(link)}`).catch(() => {});
        } else {
          window.open(link, '_blank', 'noopener');
        }
      };
    }
  }

  async function checkActiveAnnouncement(forceShow = false) {
    try {
      const res = await fetch('/api/announcements/active', { cache: 'no-store', headers: { Accept: 'application/json' } });
      if (!res.ok) return;
      const data = await res.json();
      const ann = data && data.announcement;
      if (!ann || !ann.id || !ann.message) {
        state.announcement = null;
        renderAnnouncementToast();
        return;
      }
      if (!forceShow) {
        const dismissed = localStorage.getItem('mf_dismissed_notice_id');
        if (dismissed && dismissed === String(ann.id)) return;
      }
      state.announcement = ann;
      renderAnnouncementToast();
    } catch {}
  }

  async function bootstrapAuth() {
    if (!state.token) return;
    try {
      const me = await api('/api/auth/me');
      state.user = me.user || null;
      if (state.user?.themeConfig) {
        applyServerTheme(state.user.themeConfig);
      }
      if (Array.isArray(state.user?.upcomingReminders) && state.user.upcomingReminders.length) {
        const byId = new Map();
        for (const r of [...(state.upcoming.reminders || []), ...state.user.upcomingReminders]) {
          if (r && r.id && !byId.has(r.id)) byId.set(r.id, r);
        }
        state.upcoming.reminders = [...byId.values()].slice(0, 100);
        try { localStorage.setItem('mf_upcoming_reminders_v1', JSON.stringify(state.upcoming.reminders)); } catch {}
        checkUpcomingReminders();
      }
      await refreshLibrary();
    } catch {
      state.token = '';
      state.user = null;
      localStorage.removeItem('mf.token');
    }
    updateAccountUI();
    render();
  }

  async function refreshLibrary() {
    if (!state.token) return;
    try {
      const [h, f] = await Promise.all([
        api('/api/user/history').catch(() => ({})),
        api('/api/user/favorites').catch(() => ({}))
      ]);
      if (Array.isArray(h.history)) {
        state.history = h.history;
        localStorage.setItem('mf.history', JSON.stringify(state.history));
      }
      if (Array.isArray(f.favorites)) state.favorites = f.favorites;
    } catch {}
  }

  function updateAccountUI() {
    const btn = document.getElementById('btnAccount');
    const card = document.getElementById('sidebarUserCard');
    if (state.user) {
      btn.innerHTML = `${svgIcon('user', 13)}<span>${esc(state.user.displayName || state.user.username)}</span>`;
      card.innerHTML = `<div class="su-title">${esc(state.user.displayName || state.user.username)}</div><div class="su-sub">@${esc(state.user.username)}</div>`;
    } else {
      btn.innerHTML = `${svgIcon('user', 13)}<span>Đăng nhập</span>`;
      card.innerHTML = `<div class="su-title">Chưa đăng nhập</div><div class="su-sub">Bấm để đăng nhập / đăng ký</div>`;
    }
    const adm = isAdminUser(state.user);
    document.querySelectorAll('.nav-item[data-tab="admin"], .bnav-item[data-tab="admin"]').forEach(el => {
      el.hidden = !adm;
      el.style.display = adm ? '' : 'none';
    });
    if (!adm) {
      if (state.tab === 'admin') state.tab = 'discover';
      if (state.settingsSubPage === 'admin') state.settingsSubPage = 'main';
    }
  }

  function mergeUniqueMovies(existing, incoming) {
    const seen = new Set(existing.map(m => m.slug));
    const next = existing.slice();
    for (const item of incoming || []) {
      if (item && item.slug && !seen.has(item.slug)) {
        seen.add(item.slug);
        next.push(item);
      }
    }
    return next;
  }

  function extractItems(val) {
    if (Array.isArray(val)) return val;
    if (val && Array.isArray(val.items)) return val.items;
    return [];
  }

  function deduplicateMoviesBySlug(list) {
    const out = [];
    const seen = new Set();
    for (const m of (Array.isArray(list) ? list : [])) {
      if (!m || !m.slug || seen.has(m.slug)) continue;
      seen.add(m.slug);
      out.push(m);
    }
    return out;
  }

  async function loadSeasonalTheme() {
    try {
      const data = await api('/api/theme/seasonal?limit=36', { cache: 'no-store' });
      if (data && data.ok) {
        state.seasonal.server = data;
        state.seasonal.movies = deduplicateMoviesBySlug(data.movies || []).slice(0, 36);
        applyTheme();
        syncSeasonalParticles();
      }
    } catch {}
  }

  async function loadDiscover() {
    try {
      let latestItems = [];
      let seriesItems = [];
      let singleItems = [];
      let animeItems = [];
      let recItems = [];
      let usedBootstrap = false;

      const seasonalPromise = loadSeasonalTheme();
      const recPromise = api('/api/recommendations').catch(() => ({ items: [] }));

      try {
        const boot = await api('/api/bootstrap/discover');
        latestItems = extractItems(boot.latest || boot.movies || boot.heroMovies || boot.hero || boot.phimMoi);
        seriesItems = extractItems(boot.series || boot.seriesMovies || boot.phimBo);
        singleItems = extractItems(boot.single || boot.singleMovies || boot.phimLe);
        animeItems = extractItems(boot.anime || boot.animeMovies || boot.hoatHinh);
        if (latestItems.length > 0) usedBootstrap = true;
      } catch {}

      if (!usedBootstrap) {
        const [latest, series, single, anime] = await Promise.all([
          api('/api/movies?page=1'),
          api('/api/category?type=phim-bo&page=1').catch(() => ({ items: [] })),
          api('/api/category?type=phim-le&page=1').catch(() => ({ items: [] })),
          api('/api/category?type=hoat-hinh&page=1').catch(() => ({ items: [] }))
        ]);
        latestItems = latest.items || [];
        seriesItems = series.items || [];
        singleItems = single.items || [];
        animeItems = anime.items || [];
      }

      const [, recRes] = await Promise.all([seasonalPromise, recPromise]);
      recItems = extractItems(recRes);

      state.heroMovies = latestItems;
      state.discoverPage = 1;
      state.discoverHasMore = state.heroMovies.length >= 10;
      state.seriesMovies = seriesItems;
      state.singleMovies = singleItems;
      state.animeMovies = animeItems;
      state.recommendedMovies = deduplicateMoviesBySlug(recItems);
      if (state.heroMovies[0]) {
        setAmbientUrl(resolveImg(state.heroMovies[0].poster_url || state.heroMovies[0].thumb_url));
      }
      render();
    } catch (e) {
      document.getElementById('mainContent').innerHTML = `<div class="glass-box">Không tải được dữ liệu: ${esc(e.message)} <button class="btn-accent" onclick="location.reload()">Thử lại</button></div>`;
    }
  }

  function appendCardsToGrid(gridId, btnId, incoming, hasMore) {
    const grid = document.getElementById(gridId);
    const visNew = (incoming || []).filter(m => !isBlocked(m.slug));
    if (grid && visNew.length) {
      grid.insertAdjacentHTML('beforeend', visNew.map(movieCardHtml).join(''));
    }
    const btn = document.getElementById(btnId);
    if (btn) {
      if (!hasMore) {
        const wrap = btn.closest('.load-more-wrap');
        if (wrap) wrap.remove(); else btn.remove();
      } else {
        btn.disabled = false;
        btn.textContent = 'Tải thêm phim';
      }
    }
  }

  async function loadMoreDiscover() {
    if (state.discoverLoadingMore || !state.discoverHasMore) return;
    state.discoverLoadingMore = true;
    const btn = document.getElementById('btnLoadMoreDiscover');
    if (btn) { btn.disabled = true; btn.textContent = 'Đang tải...'; }
    try {
      const nextPage = state.discoverPage + 1;
      const data = await api(`/api/movies?page=${nextPage}`);
      const items = data.items || [];
      const prevSlugs = new Set(state.heroMovies.map(m => m.slug));
      const newItems = items.filter(m => m && m.slug && !prevSlugs.has(m.slug));
      state.discoverPage = nextPage;
      state.heroMovies = mergeUniqueMovies(state.heroMovies, items);
      state.discoverHasMore = items.length >= 10;
      appendCardsToGrid('discoverGrid', 'btnLoadMoreDiscover', newItems, state.discoverHasMore);
    } catch {
      toast('Không tải thêm được phim');
      if (btn) { btn.disabled = false; btn.textContent = 'Tải thêm phim'; }
    } finally {
      state.discoverLoadingMore = false;
    }
  }

  async function fetchCategoryPage(catId, page) {
    if (catId.startsWith('cat:')) {
      return api(`/api/category?type=${encodeURIComponent(catId.slice(4))}&page=${page}`);
    }
    return api(`/api/the-loai?slug=${encodeURIComponent(catId.slice(6))}&page=${page}`);
  }

  async function selectCategory(catId) {
    state.category = catId;
    state.categoryPage = 1;
    state.categoryHasMore = false;
    state.filteredMovies = [];
    if (catId === 'all') {
      render();
      return;
    }
    render();
    try {
      const data = await fetchCategoryPage(catId, 1);
      const items = data.items || [];
      state.filteredMovies = items;
      state.categoryHasMore = items.length >= 10;
      render();
    } catch {}
  }

  async function loadMoreCategory() {
    if (state.categoryLoadingMore || !state.categoryHasMore || state.category === 'all') return;
    state.categoryLoadingMore = true;
    const btn = document.getElementById('btnLoadMoreCat');
    if (btn) { btn.disabled = true; btn.textContent = 'Đang tải...'; }
    try {
      const nextPage = state.categoryPage + 1;
      const data = await fetchCategoryPage(state.category, nextPage);
      const items = data.items || [];
      const prevSlugs = new Set(state.filteredMovies.map(m => m.slug));
      const newItems = items.filter(m => m && m.slug && !prevSlugs.has(m.slug));
      state.categoryPage = nextPage;
      state.filteredMovies = mergeUniqueMovies(state.filteredMovies, items);
      state.categoryHasMore = items.length >= 10;
      appendCardsToGrid('categoryGrid', 'btnLoadMoreCat', newItems, state.categoryHasMore);
    } catch {
      toast('Không tải thêm được phim');
      if (btn) { btn.disabled = false; btn.textContent = 'Tải thêm phim'; }
    } finally {
      state.categoryLoadingMore = false;
    }
  }

  async function directPlaySlug(slug) {
    if (!slug || heroDirectBusy) return;
    heroDirectBusy = true;
    toast('Đang mở trình phát...');
    try {
      const res = await fetchMovieDetailCached(slug);
      const movie = res.movie;
      const servers = res.episodes || [];
      if (!movie || !servers.length) {
        openDetail(slug);
        return;
      }
      const srv = servers[0] || { server_data: [] };
      const hist = state.history.find(h => h.slug === movie.slug);
      const epIdx = hist && Number.isInteger(hist.episodeIndex) && hist.episodeIndex < srv.server_data.length ? hist.episodeIndex : 0;
      openPlayer(movie, servers, 0, epIdx);
    } catch (e) {
      toast('Không phát được trực tiếp: ' + e.message);
      openDetail(slug);
    } finally {
      heroDirectBusy = false;
    }
  }

  const VI_DIACRITIC_RE = /[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ]/i;
  const PURE_CJK_RE = /^[\u3040-\u30ff\u3400-\u9fff\uac00-\ud7af\s\d:!\-–—·.,'()[\]「」『』！？：、。／/]+$/;
  const HAS_CJK_RE = /[\u3040-\u30ff\u3400-\u9fff\uac00-\ud7af]/;
  const ROMAJI_TOKEN_RE = /\b(no|wa|ga|wo|ni|kara|made|tachi|monogatari|kyoukai|kanata|shoujo|shounen|sekai|kimi|boku|ore|mahou|tensei|isekai|kuromukuro|shinonome|gekijou|saiban|kako|mirai|kimetsu|yaiba|shingeki|kyojin|jujutsu|kaisen|sousou|kusuriya|hitorigoto|kaguya|kokoro|hikari|yami|kaze|sora|hoshi|yume|kami|oni|ryuu|ouji|hime|gakuen|sensou|densetsu|bouken|yuusha|maou|seirei|tenshi|akuma|shinigami|kyoushitsu|shigatsu|ansatsu|nanatsu|taizai|shokugeki|yakusoku|fumetsu|nariagari|subarashii|hajimeru|seishun|yarou|ressha|yuukaku|katanakaji|hashira|geiko)\b/i;
  const EN_COMMON_RE = /\b(the|beyond|boundary|of|and|in|for|with|from|into|world|story|movie|season|part|demon|slayer|attack|titan|my|hero|academia|sword|art|online|game|life|way|home|country|old|men|time|die|love|war|star|wars|lord|rings|harry|potter|avengers|spider|batman|superman|iron|captain|deadpool|wolverine|stranger|things|breaking|bad|walking|dead|house|dragon|throne|arcane|cyberpunk|edgerunners|frieren|journey|end|apothecary|diaries|solo|leveling|chainsaw|one|piece|ball|bleach|black|clover|hunter|blue|lock|wind|breaker|classroom|elite|reincarnated|slime|shield|rising|eminence|shadow|jobless|overlord|rascal|dream|bunny|girl|violet|evergarden|silent|voice|your|name|weathering|you|spirited|away|howl|moving|castle|princess|mononoke)\b/i;

  function normCmp(s) {
    return String(s || '').toLowerCase().replace(/[\s\-–—:·.,!?'()[\]"“”]+/g, ' ').trim();
  }
  function stripInlineCjk(s) {
    const raw = String(s || '').trim();
    if (!raw || PURE_CJK_RE.test(raw)) return '';
    const cleaned = raw.replace(/\([\u3040-\u30ff\u3400-\u9fff\uac00-\ud7af\s:!\-–—·.,']+\)/g, '').replace(/[\u3040-\u30ff\u3400-\u9fff\uac00-\ud7af]+/g, ' ').replace(/\s{2,}/g, ' ').replace(/^[\s/|\-–—:•]+|[\s/|\-–—:•]+$/g, '').trim();
    return cleaned.length >= 2 ? cleaned : '';
  }
  function classifyTitleSeg(seg) {
    const s = String(seg || '').trim();
    if (!s) return 'empty';
    if (PURE_CJK_RE.test(s)) return 'cjk';
    if (VI_DIACRITIC_RE.test(s)) return 'vi';
    const latin = HAS_CJK_RE.test(s) ? stripInlineCjk(s) : s;
    if (!latin) return 'cjk';
    if (VI_DIACRITIC_RE.test(latin)) return 'vi';
    if (ROMAJI_TOKEN_RE.test(latin) && !EN_COMMON_RE.test(latin)) return 'romaji';
    return 'en';
  }
  function getDisplayTitles(m) {
    if (!m || typeof m !== 'object') return { primary: '', secondary: '', secondaryWithYear: '' };
    const ui = state.prefs.uiLang === 'en' ? 'en' : 'vi';
    const rawName = String(m.name || m.title || '').trim();
    const rawOrig = String(m.origin_name || m.originName || '').trim();
    const yearStr = (m.year && String(m.year).trim() && String(m.year) !== '0') ? String(m.year).trim() : '';
    let viTitle = String(m.vi_name || '').trim();
    let enTitle = String(m.en_name || '').trim();
    let romajiTitle = String(m.romaji_name || '').trim();
    let otherLatin = '';
    let cjkFallback = '';
    if (enTitle && PURE_CJK_RE.test(enTitle)) enTitle = '';
    if (romajiTitle && PURE_CJK_RE.test(romajiTitle)) romajiTitle = '';
    if (enTitle && HAS_CJK_RE.test(enTitle)) enTitle = stripInlineCjk(enTitle);
    if (romajiTitle && HAS_CJK_RE.test(romajiTitle)) romajiTitle = stripInlineCjk(romajiTitle);
    const segs = rawName.split(/\s+(?:\/|\||•|;)\s+/).concat(rawOrig.split(/\s+(?:\/|\||•|;)\s+/)).map(x => x.trim()).filter(Boolean);
    for (const seg of segs) {
      const kind = classifyTitleSeg(seg);
      const cleanSeg = (kind !== 'cjk' && HAS_CJK_RE.test(seg)) ? stripInlineCjk(seg) : seg;
      if (kind === 'vi') { if (!viTitle) viTitle = cleanSeg; }
      else if (kind === 'en') { if (!enTitle) enTitle = cleanSeg; else if (!otherLatin && normCmp(cleanSeg) !== normCmp(enTitle)) otherLatin = cleanSeg; }
      else if (kind === 'romaji') { if (!romajiTitle) romajiTitle = cleanSeg; else if (!otherLatin && normCmp(cleanSeg) !== normCmp(romajiTitle)) otherLatin = cleanSeg; }
      else if (kind === 'cjk') { if (!cjkFallback) cjkFallback = seg; }
    }
    const anyLatin = enTitle || romajiTitle || viTitle || otherLatin || stripInlineCjk(rawName) || stripInlineCjk(rawOrig);
    const isDist = (a, b) => !!(a && b && normCmp(a) && normCmp(b) && normCmp(a) !== normCmp(b));
    let primary = '';
    let secondary = '';
    if (ui === 'en') {
      primary = enTitle || romajiTitle || otherLatin || viTitle || anyLatin || rawName || rawOrig || cjkFallback;
      if (romajiTitle && isDist(primary, romajiTitle) && !normCmp(primary).includes(normCmp(romajiTitle))) secondary = romajiTitle;
      else if (otherLatin && isDist(primary, otherLatin)) secondary = otherLatin;
      else if (viTitle && isDist(primary, viTitle)) secondary = viTitle;
    } else if (viTitle) {
      primary = viTitle;
      const sp = [];
      if (enTitle && isDist(primary, enTitle)) sp.push(enTitle);
      if (romajiTitle && isDist(primary, romajiTitle) && (!enTitle || (isDist(enTitle, romajiTitle) && !normCmp(enTitle).includes(normCmp(romajiTitle))))) sp.push(romajiTitle);
      if (!sp.length && otherLatin && isDist(primary, otherLatin)) sp.push(otherLatin);
      secondary = sp.slice(0, 2).join(' • ');
    } else {
      primary = enTitle || romajiTitle || otherLatin || anyLatin || rawName || rawOrig || cjkFallback;
      if (romajiTitle && isDist(primary, romajiTitle)) secondary = romajiTitle;
      else if (enTitle && isDist(primary, enTitle)) secondary = enTitle;
      else if (otherLatin && isDist(primary, otherLatin)) secondary = otherLatin;
    }
    const secondaryWithYear = secondary ? (yearStr && !secondary.includes(yearStr) ? `${secondary} (${yearStr})` : secondary) : (yearStr ? `(${yearStr})` : '');
    return { primary, secondary, secondaryWithYear };
  }

  function cleanFranchiseTitle(raw) {
    return String(raw || '').replace(/^[\s:\-–—•|·/.,]+|[\s:\-–—•|·/]+$/g, '').replace(/\s{2,}/g, ' ').trim();
  }

  function buildOrthoFlexPattern(prefixStr) {
    const clean = cleanFranchiseTitle(prefixStr);
    if (!clean || clean.length < 3) return '';
    return clean.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')
      .replace(/['’‘`]/g, "['’‘`]?")
      .replace(/[ìỳ]/gi, '[ìỳ]')
      .replace(/[íý]/gi, '[íý]')
      .replace(/[ỉỷ]/gi, '[ỉỷ]')
      .replace(/[ĩỹ]/gi, '[ĩỹ]')
      .replace(/[ịỵ]/gi, '[ịỵ]')
      .replace(/(?:òa|oà)/gi, '(?:òa|oà)')
      .replace(/(?:óa|oá)/gi, '(?:óa|oá)')
      .replace(/(?:ỏa|oả)/gi, '(?:ỏa|oả)')
      .replace(/(?:õa|oã)/gi, '(?:õa|oã)')
      .replace(/(?:ọa|oạ)/gi, '(?:ọa|oạ)')
      .replace(/(?:ùy|uỳ)/gi, '(?:ùy|uỳ)')
      .replace(/(?:úy|uý)/gi, '(?:úy|uý)')
      .replace(/(?:ủy|uỷ)/gi, '(?:ủy|uỷ)')
      .replace(/(?:ũy|uỹ)/gi, '(?:ũy|uỹ)')
      .replace(/(?:ụy|uỵ)/gi, '(?:ụy|uỵ)')
      .replace(/\s+/g, '[\\s:\\-–—•|·]+');
  }

  function sortFranchiseList(rawList) {
    const arr = Array.isArray(rawList) ? rawList.slice() : [];
    const hasSort = arr.some(x => x && typeof x.sortIndex === 'number');
    return arr.map((s, idx) => ({ s, idx })).sort((a, b) => {
      const la = (a.s && a.s.isLiveAction === true) ? 1 : 0;
      const lb = (b.s && b.s.isLiveAction === true) ? 1 : 0;
      if (la !== lb) return la - lb;
      if (hasSort) {
        const sa = typeof a.s.sortIndex === 'number' ? a.s.sortIndex : 9999;
        const sb = typeof b.s.sortIndex === 'number' ? b.s.sortIndex : 9999;
        if (sa !== sb) return sa - sb;
      }
      return a.idx - b.idx;
    }).map(x => x.s);
  }

  function formatFranchiseSeasonChip(s, frMeta, list) {
    const ui = state.prefs.uiLang === 'en' ? 'en' : 'vi';
    const meta = frMeta || {};
    const prefixes = [meta.baseTitleVi, meta.baseTitleEn, meta.baseTitleRomaji, meta.baseTitle]
      .map(x => cleanFranchiseTitle(x)).filter(x => x.length >= 3).sort((a, b) => b.length - a.length);
    const pats = prefixes.map(buildOrthoFlexPattern).filter(Boolean);
    const hasSeason2 = (list || []).some(it => {
      if (Number(it && it.seasonNumber) >= 2) return true;
      const pr = `${it?.name || ''} ${it?.nameVi || ''} ${it?.nameEn || ''} ${it?.fullTitle || ''} ${it?.slug || ''}`;
      return /(?:phần|phan|season|ss|mùa|mua)[\s\-_]*(?:[2-9]|\d{2,}|ii|iii|iv)\b/i.test(pr);
    });
    let cur = String(ui === 'en' ? (s.nameEn || s.name || s.title || s.fullTitle || '') : (s.nameVi || s.name || s.title || s.fullTitle || '')).trim();
    const rawPicked = cur;
    for (const pat of pats) {
      if (new RegExp(`^${pat}[\\s:!\\-–—.]*$`, 'i').test(cur)) { cur = ''; break; }
      const leadRe = new RegExp(`^${pat}(?:\\s*[:\\-–—!|•/]+\\s*|\\s+(?=(?:Movie|Phần|Phan|Season|SS|Mùa|OVA|ONA|Special|SP|Mini|Idol|Shinonome|Chapter|Part|Arc|Episode|Tập|\\d+|II|III|IV|V|VI)\\b))`, 'i');
      if (leadRe.test(cur)) { cur = cur.replace(leadRe, '').trim(); break; }
      const trailRe = new RegExp(`(?:\\s*[:\\-–—|•]+\\s*)${pat}(\\s*\\((?:Live-Action|Movie|OVA|ONA|Special|TV)\\))?[\\s.!]*$`, 'i');
      if (trailRe.test(cur)) {
        const cand = cur.replace(trailRe, '$1').trim();
        if (cand.length >= 2) { cur = cand; break; }
      }
    }
    cur = cur.replace(/^[:\-–—•|\s]+|[:\-–—•|\s]+$/g, '').trim();
    if (!cur || /^tv\s*series$/i.test(cur)) {
      cur = /^tv\s*series$/i.test(rawPicked) ? 'TV Series' : (hasSeason2 ? (ui === 'en' ? 'Season 1' : 'Phần 1') : 'TV Series');
    } else if (ui === 'en' && !s.nameEn) {
      cur = cur.replace(/^Phần\s+(\d+)\b/i, 'Season $1').replace(/^Mùa\s+(\d+)\b/i, 'Season $1');
    } else if (ui === 'vi' && !s.nameVi) {
      cur = cur.replace(/^Season\s+(\d+)\b/i, 'Phần $1');
    }
    if (s && s.isLiveAction === true) {
      cur = cur.replace(/\s*\((?:Movie|Phim\s*Lẻ)\)\s*/gi, ' ').replace(/\s{2,}/g, ' ').trim();
      if (!/\(\s*live[\s\-]*action\s*\)/i.test(cur)) cur += ' (Live-Action)';
    }
    const fullTip = (ui === 'en' ? (s.originName || s.fullTitle || cur) : (s.fullTitle || cur)) + (s.year ? ` (${s.year})` : '');
    return { label: cur, tooltip: fullTip };
  }

  function tr(vi, en) {
    return state.prefs.uiLang === 'en' ? en : vi;
  }

  function formatSubBadge(m) {
    const subs = Array.isArray(m && m.sub_langs) ? m.sub_langs : [];
    const ui = state.prefs.uiLang === 'en' ? 'en' : 'vi';
    const rawLang = String((m && m.lang) || 'Vietsub').trim();
    if (subs.length >= 2) {
      const viMap = { vi: 'Vietsub', en: 'Engsub', zh: 'Sub Trung', ja: 'Sub Nhật', ko: 'Sub Hàn', th: 'Sub Thái' };
      const enMap = { vi: 'VI Sub', en: 'EN Sub', zh: 'ZH Sub', ja: 'JA Sub', ko: 'KO Sub', th: 'TH Sub' };
      const map = ui === 'en' ? enMap : viMap;
      const ordered = [...subs].sort((a, b) => ((a === 'vi' ? 0 : (a === 'en' ? 1 : 2)) - (b === 'vi' ? 0 : (b === 'en' ? 1 : 2))));
      const top = ordered.slice(0, 2).map(c => map[c] || c.toUpperCase());
      const extra = ordered.length > 2 ? ` +${ordered.length - 2}` : '';
      return top.join(' + ') + extra;
    }
    if (ui === 'en') {
      return rawLang.replace(/Vietsub/gi, 'VI Sub').replace(/Engsub/gi, 'EN Sub').replace(/Thuyết Minh/gi, 'Voiceover').replace(/Lồng Tiếng/gi, 'Dubbed');
    }
    return rawLang || 'Vietsub';
  }

  function openDesktopLanguageModal(isOnboarding) {
    const root = document.getElementById('modalRoot');
    if (!root) return;
    const selUi = state.prefs.uiLang === 'en' ? 'en' : 'vi';
    root.innerHTML = `
      <div class="modal-backdrop" id="langModalBackdrop">
        <div class="modal-card" style="max-width:460px">
          <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:8px">
            <strong style="font-size:18px">${isOnboarding ? 'Chọn ngôn ngữ / Choose Language' : tr('Ngôn ngữ & Phụ đề', 'Language & Subtitles')}</strong>
            ${isOnboarding ? '' : `<button class="p-btn p-btn-icon" id="btnCloseLangModal">${svgIcon('close', 14)}</button>`}
          </div>
          <div style="font-size:12.5px;color:var(--text-secondary);margin-bottom:14px">
            ${isOnboarding ? 'Chọn ngôn ngữ hiển thị và phụ đề mặc định khi mở phim:' : tr('Chọn ngôn ngữ ứng dụng và phụ đề mặc định:', 'Choose app language and default subtitle:')}
          </div>
          <div style="display:flex;flex-direction:column;gap:8px">
            <button class="s-row clickable" id="btnPickLangVi" style="border-radius:12px;border:1.5px solid ${selUi === 'vi' ? 'var(--accent)' : 'var(--card-stroke)'};background:var(--card-fill);padding:14px">
              <div style="text-align:left">
                <div style="font-weight:700;font-size:14px">Tiếng Việt</div>
                <div class="s-sub">Giao diện Tiếng Việt • Phụ đề mặc định: Tiếng Việt</div>
              </div>
              <span style="font-weight:800;color:var(--accent)">VI</span>
            </button>
            <button class="s-row clickable" id="btnPickLangEn" style="border-radius:12px;border:1.5px solid ${selUi === 'en' ? 'var(--accent)' : 'var(--card-stroke)'};background:var(--card-fill);padding:14px">
              <div style="text-align:left">
                <div style="font-weight:700;font-size:14px">English</div>
                <div class="s-sub">English UI • Default Subtitle: English</div>
              </div>
              <span style="font-weight:800;color:var(--accent)">EN</span>
            </button>
          </div>
        </div>
      </div>`;
    const choose = (lang) => {
      state.prefs.uiLang = lang;
      state.prefs.defaultSubLang = lang;
      state.prefs.langOnboarded = true;
      savePrefs();
      root.innerHTML = '';
      render();
    };
    document.getElementById('btnPickLangVi').onclick = () => choose('vi');
    document.getElementById('btnPickLangEn').onclick = () => choose('en');
    const cl = document.getElementById('btnCloseLangModal');
    if (cl) cl.onclick = () => { root.innerHTML = ''; };
  }

  const RANDOM_FILTER_KEY = 'mf.randomFilter.v1';
  const RANDOM_FORMATS = [
    { id: '', label: 'Tất cả định dạng' },
    { id: 'single', label: 'Phim lẻ' },
    { id: 'series', label: 'Phim bộ' },
    { id: 'hoathinh', label: 'Hoạt hình' }
  ];
  const RANDOM_MIN_YEARS = [
    { id: '', label: 'Mọi năm' },
    { id: '2025', label: 'Từ 2025' },
    { id: '2024', label: 'Từ 2024' },
    { id: '2022', label: 'Từ 2022' },
    { id: '2020', label: 'Từ 2020' },
    { id: '2015', label: 'Từ 2015' },
    { id: '2010', label: 'Từ 2010' }
  ];
  const RANDOM_INCLUDE_GENRES = [
    { slug: 'hanh-dong', label: 'Hành động' },
    { slug: 'vien-tuong', label: 'Viễn tưởng' },
    { slug: 'kinh-di', label: 'Kinh dị' },
    { slug: 'hai-huoc', label: 'Hài hước' },
    { slug: 'phieu-luu', label: 'Phiêu lưu' },
    { slug: 'hinh-su', label: 'Hình sự' },
    { slug: 'bi-an', label: 'Bí ẩn' },
    { slug: 'vo-thuat', label: 'Võ thuật' },
    { slug: 'hoat-hinh', label: 'Hoạt hình' },
    { slug: 'co-trang', label: 'Cổ trang' }
  ];
  const RANDOM_EXCLUDE_GENRES = [
    { slug: 'tinh-cam', label: 'Tình cảm' },
    { slug: 'ai', label: 'Phim AI' },
    { slug: 'tam-ly', label: 'Tâm lý' },
    { slug: 'chinh-kich', label: 'Chính kịch' },
    { slug: 'tai-lieu', label: 'Tài liệu' },
    { slug: 'phim-18', label: '18+' },
    { slug: 'gia-dinh', label: 'Gia đình' },
    { slug: 'hoc-duong', label: 'Học đường' },
    { slug: 'am-nhac', label: 'Âm nhạc' },
    { slug: 'kinh-di', label: 'Kinh dị' },
    { slug: 'co-trang', label: 'Cổ trang' }
  ];
  let randomSeenSlugs = [];
  let randomFilterState = (() => {
    const raw = safeJsonParse(localStorage.getItem(RANDOM_FILTER_KEY) || 'null', null);
    if (raw && typeof raw === 'object') {
      return {
        type: String(raw.type || ''),
        minYear: String(raw.minYear || ''),
        include: Array.isArray(raw.include) ? raw.include.slice() : [],
        exclude: Array.isArray(raw.exclude) ? raw.exclude.slice() : []
      };
    }
    return { type: '', minYear: '', include: [], exclude: [] };
  })();

  function saveRandomFilterState() {
    try { localStorage.setItem(RANDOM_FILTER_KEY, JSON.stringify(randomFilterState)); } catch {}
  }

  function openRandomMovieModal() {
    const root = document.getElementById('modalRoot');
    if (!root) return;
    let rolledMovie = null;

    const closeModal = () => {
      root.innerHTML = '';
      if (typeof restoreGamepadFocusIfActive === 'function') restoreGamepadFocusIfActive();
    };

    const renderChips = () => {
      const incBox = document.getElementById('rndIncludeChips');
      const excBox = document.getElementById('rndExcludeChips');
      if (incBox) {
        incBox.innerHTML = RANDOM_INCLUDE_GENRES.map(g => {
          const on = randomFilterState.include.includes(g.slug);
          return `<button type="button" class="rnd-chip ${on ? 'active-inc' : ''}" data-rnd-inc="${esc(g.slug)}">${esc(g.label)}</button>`;
        }).join('');
        incBox.querySelectorAll('[data-rnd-inc]').forEach(btn => {
          btn.onclick = () => {
            const slug = btn.dataset.rndInc;
            const i = randomFilterState.include.indexOf(slug);
            if (i >= 0) randomFilterState.include.splice(i, 1);
            else {
              randomFilterState.include.push(slug);
              randomFilterState.exclude = randomFilterState.exclude.filter(x => x !== slug);
            }
            randomSeenSlugs = [];
            saveRandomFilterState();
            renderChips();
            roll(false);
          };
        });
      }
      if (excBox) {
        excBox.innerHTML = RANDOM_EXCLUDE_GENRES.map(g => {
          const on = randomFilterState.exclude.includes(g.slug);
          return `<button type="button" class="rnd-chip ${on ? 'active-exc' : ''}" data-rnd-exc="${esc(g.slug)}">${esc(g.label)}</button>`;
        }).join('');
        excBox.querySelectorAll('[data-rnd-exc]').forEach(btn => {
          btn.onclick = () => {
            const slug = btn.dataset.rndExc;
            const i = randomFilterState.exclude.indexOf(slug);
            if (i >= 0) randomFilterState.exclude.splice(i, 1);
            else {
              randomFilterState.exclude.push(slug);
              randomFilterState.include = randomFilterState.include.filter(x => x !== slug);
            }
            randomSeenSlugs = [];
            saveRandomFilterState();
            renderChips();
            roll(false);
          };
        });
      }
    };

    const roll = async (allowRepeat) => {
      const previewEl = document.getElementById('rndPreviewBox');
      const countEl = document.getElementById('rndMatchedCount');
      const watchBtn = document.getElementById('btnRndWatch');
      if (!previewEl) return;
      rolledMovie = null;
      if (watchBtn) watchBtn.disabled = true;
      previewEl.innerHTML = '<div style="font-size:12.5px;color:var(--text-secondary)">Đang chọn phim hợp gu...</div>';

      const blockedSlugs = (state.blocked || []).map(x => x.slug).filter(Boolean);
      const skip = allowRepeat ? blockedSlugs : Array.from(new Set([...blockedSlugs, ...randomSeenSlugs]));
      const params = new URLSearchParams();
      if (randomFilterState.type) params.set('type', randomFilterState.type);
      if (randomFilterState.minYear) params.set('minYear', randomFilterState.minYear);
      if (randomFilterState.include.length) params.set('include', randomFilterState.include.join(','));
      if (randomFilterState.exclude.length) params.set('exclude', randomFilterState.exclude.join(','));
      if (skip.length) params.set('excludeSlugs', skip.slice(0, 80).join(','));
      params.set('t', String(Date.now()));

      try {
        const res = await api('/api/movie/random?' + params.toString(), { cache: 'no-store' });
        if ((!res || !res.ok || !res.movie) && randomSeenSlugs.length > 0 && !allowRepeat) {
          randomSeenSlugs = [];
          return roll(true);
        }
        if (!res || !res.ok || !res.movie) {
          previewEl.innerHTML = `<div style="font-size:12.5px;color:#fda4af">${esc(res?.error || 'Không có phim nào khớp bộ lọc.')}</div>`;
          if (countEl) countEl.textContent = '0 phim phù hợp';
          return;
        }
        const mv = res.movie;
        rolledMovie = mv;
        randomSeenSlugs.push(mv.slug);
        if (randomSeenSlugs.length > 20) randomSeenSlugs.shift();

        const t = getDisplayTitles(mv);
        const title = t.primary || mv.name || mv.slug;
        const poster = resolveImg(mv.poster_url || mv.thumb_url) || IMG_FALLBACK_SVG;
        const fallback = resolveImg(mv.thumb_url || mv.poster_url) || IMG_FALLBACK_SVG;
        const meta = [mv.year, mv.quality || 'FHD', mv.lang].filter(Boolean).join(' • ');
        const genres = Array.isArray(mv.category) ? mv.category.slice(0, 4).map(c => c?.name || '').filter(Boolean).join(' • ') : '';

        previewEl.innerHTML = `
          <img class="rnd-poster" src="${esc(poster)}" onerror="this.onerror=null;this.src='${esc(fallback)}'" alt="${esc(title)}" />
          <div class="rnd-preview-meta">
            <div style="font-size:15px;font-weight:700;color:var(--text-primary);white-space:nowrap;overflow:hidden;text-overflow:ellipsis">${esc(title)}</div>
            ${t.secondary ? `<div style="font-size:12px;color:var(--text-secondary);white-space:nowrap;overflow:hidden;text-overflow:ellipsis">${esc(t.secondary)}</div>` : ''}
            ${meta ? `<div style="font-size:12px;font-weight:600;color:var(--accent)">${esc(meta)}</div>` : ''}
            ${genres ? `<div style="font-size:11.5px;color:var(--text-secondary);white-space:nowrap;overflow:hidden;text-overflow:ellipsis">${esc(genres)}</div>` : ''}
          </div>`;
        if (countEl) countEl.textContent = `Khớp ${res.totalMatched || 0} phim theo bộ lọc`;
        if (watchBtn) watchBtn.disabled = false;
      } catch (e) {
        previewEl.innerHTML = `<div style="font-size:12.5px;color:#f87171">Lỗi kết nối máy chủ: ${esc(e.message || '')}</div>`;
      }
    };

    root.innerHTML = `
      <div class="modal-backdrop" id="rndBackdrop">
        <div class="modal-card rnd-modal-card" role="dialog" aria-modal="true">
          <div style="display:flex;justify-content:space-between;align-items:center;gap:8px;margin-bottom:4px">
            <div style="display:flex;align-items:center;gap:8px">
              ${svgIcon('dice', 18)}
              <strong style="font-size:17px">Random Phim</strong>
            </div>
            <div style="display:flex;align-items:center;gap:6px">
              <button type="button" class="tb-btn" id="btnRndReset">Đặt lại</button>
              <button type="button" class="p-btn p-btn-icon" id="btnRndClose" title="Đóng (Esc)">${svgIcon('close', 14)}</button>
            </div>
          </div>
          <div class="rnd-select-row">
            <select id="rndTypeSelect" class="rnd-select">
              ${RANDOM_FORMATS.map(o => `<option value="${esc(o.id)}" ${randomFilterState.type === o.id ? 'selected' : ''}>${esc(o.label)}</option>`).join('')}
            </select>
            <select id="rndYearSelect" class="rnd-select">
              ${RANDOM_MIN_YEARS.map(o => `<option value="${esc(o.id)}" ${randomFilterState.minYear === o.id ? 'selected' : ''}>${esc(o.label)}</option>`).join('')}
            </select>
          </div>
          <div class="rnd-section-label">Muốn xem</div>
          <div class="rnd-chips" id="rndIncludeChips"></div>
          <div class="rnd-section-label">Loại trừ (né phim không hợp gu)</div>
          <div class="rnd-chips" id="rndExcludeChips"></div>
          <div class="rnd-preview" id="rndPreviewBox"></div>
          <div class="rnd-actions">
            <span id="rndMatchedCount" style="font-size:11.5px;color:var(--text-secondary)"></span>
            <div style="display:flex;gap:8px">
              <button type="button" class="tb-btn" id="btnRndRoll" style="padding:8px 13px;border-radius:10px">
                ${svgIcon('dice', 14)}
                <span>Random khác</span>
              </button>
              <button type="button" class="btn-accent" id="btnRndWatch" disabled style="padding:8px 15px;border-radius:10px">
                ${svgIcon('play', 14)}
                <span>Xem ngay</span>
              </button>
            </div>
          </div>
        </div>
      </div>`;

    document.getElementById('rndBackdrop').onclick = (e) => {
      if (e.target && e.target.id === 'rndBackdrop') closeModal();
    };
    document.getElementById('btnRndClose').onclick = closeModal;
    document.getElementById('btnRndReset').onclick = () => {
      randomFilterState = { type: '', minYear: '', include: [], exclude: [] };
      randomSeenSlugs = [];
      saveRandomFilterState();
      document.getElementById('rndTypeSelect').value = '';
      document.getElementById('rndYearSelect').value = '';
      renderChips();
      roll(false);
    };
    document.getElementById('rndTypeSelect').onchange = (e) => {
      randomFilterState.type = e.target.value;
      randomSeenSlugs = [];
      saveRandomFilterState();
      roll(false);
    };
    document.getElementById('rndYearSelect').onchange = (e) => {
      randomFilterState.minYear = e.target.value;
      randomSeenSlugs = [];
      saveRandomFilterState();
      roll(false);
    };
    document.getElementById('btnRndRoll').onclick = () => roll(false);
    document.getElementById('btnRndWatch').onclick = () => {
      if (!rolledMovie || !rolledMovie.slug) return;
      const targetSlug = rolledMovie.slug;
      closeModal();
      openDetail(targetSlug);
    };

    renderChips();
    roll(false);
  }

  function movieCardHtml(m) {
    const primary = resolveImg(m.poster_url || m.thumb_url) || IMG_FALLBACK_SVG;
    const secondary = resolveImg(m.thumb_url || m.poster_url) || '';
    const badge = m.quality || m.episode_current || '';
    const yr = m.year ? `${m.year} / ` : '';
    const t = getDisplayTitles(m);
    const dispTitle = t.primary || m.name || m.slug;
    const tip = t.secondary ? `${dispTitle} (${t.secondary})` : dispTitle;
    return `
      <div class="movie-card" data-slug="${esc(m.slug)}" title="${esc(tip)}">
        <div class="poster-wrap">
          <img loading="lazy" decoding="async" src="${esc(primary)}" data-fallback="${esc(secondary)}" alt="${esc(dispTitle)}" />
          ${badge ? `<span class="poster-badge">${esc(badge)}</span>` : ''}
        </div>
        <div class="movie-name">${esc(dispTitle)}</div>
        <div class="movie-meta">${esc(yr + formatSubBadge(m))}</div>
      </div>`;
  }

  function railSectionHtml(title, cardsHtml, railId) {
    return `
      <div class="section-hdr">
        <h3 class="section-title">${esc(title)}</h3>
        <div class="rail-nav-group">
          <button class="rail-nav-btn" data-rail-target="${esc(railId)}" data-rail-dir="-1" title="Cuộn trái">${svgIcon('chevLeft', 14)}</button>
          <button class="rail-nav-btn" data-rail-target="${esc(railId)}" data-rail-dir="1" title="Cuộn phải">${svgIcon('chevRight', 14)}</button>
        </div>
      </div>
      <div class="rail" id="${esc(railId)}">${cardsHtml}</div>`;
  }

  function getFeaturedHeroList() {
    return state.heroMovies.filter(m => !isBlocked(m.slug)).slice(0, 5);
  }

  function heroBannerHtml(featured) {
    const hero = featured[state.heroIdx] || featured[0];
    if (!hero) return '';
    const bg = resolveImg(hero.thumb_url || hero.poster_url) || IMG_FALLBACK_SVG;
    const bgFb = resolveImg(hero.poster_url) || '';
    const ht = getDisplayTitles(hero);
    return `
      <div class="hero-card" id="heroCard">
        <img class="hero-bg" id="heroBgImg" decoding="async" src="${esc(bg)}" data-fallback="${esc(bgFb)}" alt="" />
        <div class="hero-grad"></div>
        ${featured.length > 1 ? `
          <button class="hero-nav hero-prev" id="btnHeroPrev" title="Phim trước" aria-label="Phim trước">${svgIcon('chevLeft', 18)}</button>
          <button class="hero-nav hero-next" id="btnHeroNext" title="Phim tiếp" aria-label="Phim tiếp">${svgIcon('chevRight', 18)}</button>
        ` : ''}
        <div class="hero-body">
          <span class="hero-tag" id="heroTag">${tr('PHIM MỚI', 'NEW')} / ${esc(hero.quality || 'HD')} / ${esc(formatSubBadge(hero))}</span>
          <h2 class="hero-title" id="heroTitle">${esc(ht.primary || hero.name)}</h2>
          <div class="hero-sub" id="heroSub">${esc(ht.secondaryWithYear)}</div>
          <div class="hero-actions">
            <button class="btn-accent hero-btn" id="btnHeroPlay" data-hero-play="${esc(hero.slug)}">${svgIcon('play', 14)}<span>${tr('Xem ngay', 'Watch Now')}</span></button>
            <button class="btn-glass hero-btn" id="btnHeroDetail" data-open-slug="${esc(hero.slug)}">${svgIcon('info', 14)}<span>${tr('Chi tiết', 'Details')}</span></button>
            <button class="btn-glass hero-btn" id="btnHeroFav" data-fav-slug="${esc(hero.slug)}">${svgIcon(isFavorite(hero.slug) ? 'check' : 'plus', 14)}<span>${isFavorite(hero.slug) ? tr('Đã lưu', 'Saved') : tr('Tủ phim', 'My List')}</span></button>
          </div>
        </div>
      </div>
      <div class="hero-dots" id="heroDots">
        ${featured.map((_, i) => `<button class="hero-dot ${i === state.heroIdx ? 'active' : ''}" data-hero-idx="${i}" aria-label="Slide ${i + 1}"></button>`).join('')}
      </div>`;
  }

  function updateHeroInPlace() {
    const featured = getFeaturedHeroList();
    if (!featured.length) return;
    if (state.heroIdx >= featured.length) state.heroIdx = 0;
    const hero = featured[state.heroIdx];
    const bgImg = document.getElementById('heroBgImg');
    const tagEl = document.getElementById('heroTag');
    const titleEl = document.getElementById('heroTitle');
    const subEl = document.getElementById('heroSub');
    const playBtn = document.getElementById('btnHeroPlay');
    const detBtn = document.getElementById('btnHeroDetail');
    const favBtn = document.getElementById('btnHeroFav');
    const dots = document.getElementById('heroDots');
    if (!bgImg || !dots) return;

    const bg = resolveImg(hero.thumb_url || hero.poster_url) || IMG_FALLBACK_SVG;
    const bgFb = resolveImg(hero.poster_url) || '';
    bgImg.setAttribute('data-fb-step', '0');
    bgImg.setAttribute('data-fallback', bgFb);
    if (bgImg.src !== bg) bgImg.src = bg;
    const ht = getDisplayTitles(hero);
    if (tagEl) tagEl.textContent = `${tr('PHIM MỚI', 'NEW')} / ${hero.quality || 'HD'} / ${formatSubBadge(hero)}`;
    if (titleEl) titleEl.textContent = ht.primary || hero.name || '';
    if (subEl) subEl.textContent = ht.secondaryWithYear || '';
    if (playBtn) playBtn.dataset.heroPlay = hero.slug;
    if (detBtn) detBtn.dataset.openSlug = hero.slug;
    if (favBtn) {
      favBtn.dataset.favSlug = hero.slug;
      const fav = isFavorite(hero.slug);
      favBtn.innerHTML = `${svgIcon(fav ? 'check' : 'plus', 14)}<span>${fav ? tr('Đã lưu', 'Saved') : tr('Tủ phim', 'My List')}</span>`;
    }
    dots.querySelectorAll('.hero-dot').forEach((d, idx) => {
      d.classList.toggle('active', idx === state.heroIdx);
    });
    requestAnimationFrame(() => mountSeasonalOrnaments());
  }

  function bindHeroEvents() {
    const mc = document.getElementById('mainContent');
    if (!mc) return;
    const btnPrev = document.getElementById('btnHeroPrev');
    const btnNext = document.getElementById('btnHeroNext');
    const featured = getFeaturedHeroList();
    if (btnPrev && featured.length) {
      btnPrev.onclick = () => {
        state.heroIdx = (state.heroIdx - 1 + featured.length) % featured.length;
        updateHeroInPlace();
        resetHeroAutoTimer();
      };
    }
    if (btnNext && featured.length) {
      btnNext.onclick = () => {
        state.heroIdx = (state.heroIdx + 1) % featured.length;
        updateHeroInPlace();
        resetHeroAutoTimer();
      };
    }
    mc.querySelectorAll('[data-hero-idx]').forEach(el => {
      el.onclick = () => {
        state.heroIdx = parseInt(el.dataset.heroIdx, 10) || 0;
        updateHeroInPlace();
        resetHeroAutoTimer();
      };
    });
    mc.querySelectorAll('[data-hero-play]').forEach(el => {
      el.onclick = () => directPlaySlug(el.dataset.heroPlay);
    });
    mc.querySelectorAll('[data-open-slug]').forEach(el => {
      el.onclick = () => openDetail(el.dataset.openSlug);
    });
    mc.querySelectorAll('[data-fav-slug]').forEach(el => {
      el.onclick = async () => {
        if (!state.token) { openAuthModal(); return; }
        const slug = el.dataset.favSlug;
        const m = state.heroMovies.find(x => x.slug === slug);
        if (!m) return;
        try {
          const r = await api('/api/user/favorites/toggle', {
            method: 'POST',
            json: { slug: m.slug, name: m.name, poster: m.poster_url || m.thumb_url || '', year: m.year || 0, quality: m.quality || 'HD', lang: m.lang || 'Vietsub' }
          });
          if (Array.isArray(r.favorites)) state.favorites = r.favorites;
          const fav = isFavorite(slug);
          el.innerHTML = `${svgIcon(fav ? 'check' : 'plus', 14)}<span>${fav ? 'Đã lưu' : 'Tủ phim'}</span>`;
        } catch {}
      };
    });
  }

  function resetHeroAutoTimer() {
    clearInterval(heroAutoTimer);
    heroAutoTimer = setInterval(() => {
      if (document.hidden || state.tab !== 'discover' || state.category !== 'all' || state.detailSlug || playerCtrl.isOpen()) return;
      const featured = getFeaturedHeroList();
      if (featured.length <= 1) return;
      state.heroIdx = (state.heroIdx + 1) % featured.length;
      updateHeroInPlace();
    }, 7000);
  }

  function makeSlotRng(slotId) {
    let s = 2166136261;
    const str = String(slotId || 'snow');
    for (let i = 0; i < str.length; i++) {
      s ^= str.charCodeAt(i);
      s = Math.imul(s, 16777619);
    }
    return () => {
      s = (s + 0x6D2B79F5) | 0;
      let t = Math.imul(s ^ (s >>> 15), 1 | s);
      t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    };
  }

  function renderSnowCapCanvas(el, slotId, cfg) {
    if (!el) return;
    const insetX = cfg.insetX || 0;
    const rawW = el.offsetWidth - insetX * 2;
    if (rawW < 18) {
      if (el.dataset.mfSnowRetry !== '1') {
        el.dataset.mfSnowRetry = '1';
        requestAnimationFrame(() => renderSnowCapCanvas(el, slotId, cfg));
      }
      return;
    }
    delete el.dataset.mfSnowRetry;

    const cssW = Math.max(22, Math.round(rawW));
    const cssH = cfg.height;
    const dpr = Math.min(window.devicePixelRatio || 1, 2);

    const c = document.createElement('canvas');
    c.className = 'mf-seasonal-ornament mf-snow-cap-canvas';
    c.setAttribute('aria-hidden', 'true');
    c.width = Math.round(cssW * dpr);
    c.height = Math.round(cssH * dpr);
    c.style.cssText = `top:${cfg.top}px;left:${insetX}px;width:${cssW}px;height:${cssH}px;`;

    const ctx = c.getContext('2d');
    if (!ctx) return;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);

    const rnd = makeSlotRng(slotId + '-' + Math.round(cssW / 12));
    const baseY = cfg.baseY || 7;
    const amp = cfg.moundAmp || 3;
    const isHero = Boolean(cfg.icicles);

    const f1 = 2 + rnd() * 2.2, p1 = rnd() * Math.PI * 2;
    const f2 = 4.5 + rnd() * 3.5, p2 = rnd() * Math.PI * 2;
    const f3 = 8 + rnd() * 5, p3 = rnd() * Math.PI * 2;
    const fb1 = 2.6 + rnd() * 2.4, pb1 = rnd() * Math.PI * 2;
    const fb2 = 6 + rnd() * 4, pb2 = rnd() * Math.PI * 2;

    const step = 2;
    const ptsTop = [];
    const ptsBot = [];
    for (let x = 0; x <= cssW; x += step) {
      const cx = Math.min(cssW, x);
      const t = cssW > 0 ? cx / cssW : 0;
      const env = Math.pow(Math.sin(t * Math.PI), 0.55);
      const u = t * Math.PI;
      const hillTop = 0.52 * (0.5 + 0.5 * Math.sin(u * f1 + p1))
        + 0.32 * (0.5 + 0.5 * Math.sin(u * f2 + p2))
        + 0.16 * (0.5 + 0.5 * Math.sin(u * f3 + p3));
      const undulBot = 0.62 * (0.5 + 0.5 * Math.sin(u * fb1 + pb1))
        + 0.38 * (0.5 + 0.5 * Math.cos(u * fb2 + pb2));

      let ty, by;
      if (isHero) {
        ty = 0;
        by = 3.2 + (3.8 + amp * 1.15 * (0.35 + 0.65 * hillTop) + 2.2 * undulBot) * env;
      } else {
        const rimY = baseY;
        ty = rimY - (1.2 + amp * (0.55 + 0.8 * hillTop)) * env;
        by = rimY + (0.7 + 2.3 * undulBot) * env;
      }
      ptsTop.push([cx, ty]);
      ptsBot.push([cx, by]);
    }
    if (ptsTop[ptsTop.length - 1][0] < cssW) {
      ptsTop.push([cssW, isHero ? 0 : baseY]);
      ptsBot.push([cssW, isHero ? 3.2 : baseY]);
    }

    const traceSilhouette = () => {
      ctx.beginPath();
      ctx.moveTo(ptsTop[0][0], ptsTop[0][1]);
      for (let i = 1; i < ptsTop.length; i++) ctx.lineTo(ptsTop[i][0], ptsTop[i][1]);
      for (let i = ptsBot.length - 1; i >= 0; i--) ctx.lineTo(ptsBot[i][0], ptsBot[i][1]);
      ctx.closePath();
    };

    // 1. Sculpted snow drift fill + cool underside drop shadow
    const snowGrad = ctx.createLinearGradient(0, 0, 0, baseY + amp + 4);
    snowGrad.addColorStop(0, '#ffffff');
    snowGrad.addColorStop(0.58, '#eef5fe');
    snowGrad.addColorStop(1, '#bfd7f0');
    ctx.save();
    ctx.shadowColor = 'rgba(7, 16, 34, 0.46)';
    ctx.shadowBlur = 4;
    ctx.shadowOffsetY = 1.6;
    traceSilhouette();
    ctx.fillStyle = snowGrad;
    ctx.fill();
    ctx.restore();

    // 2. Clipped internal pillow shading & frost speckles
    ctx.save();
    traceSilhouette();
    ctx.clip();

    const puffCount = Math.max(10, Math.min(200, Math.round(cssW / 11)));
    for (let i = 0; i < puffCount; i++) {
      const frac = (i + 0.5) / puffCount;
      const idx = Math.min(ptsTop.length - 1, Math.floor(frac * (ptsTop.length - 1)));
      const px = ptsTop[idx][0] + (rnd() - 0.5) * 4;
      const py = ptsTop[idx][1] + (ptsBot[idx][1] - ptsTop[idx][1]) * (0.28 + rnd() * 0.28);
      const pr = 4 + rnd() * (isHero ? 7.5 : 4.5);
      const pg = ctx.createRadialGradient(px, py - pr * 0.2, 0.4, px, py, pr);
      pg.addColorStop(0, 'rgba(255, 255, 255, 0.85)');
      pg.addColorStop(0.6, 'rgba(241, 248, 255, 0.35)');
      pg.addColorStop(1, 'rgba(220, 236, 252, 0)');
      ctx.fillStyle = pg;
      ctx.beginPath();
      ctx.arc(px, py, pr, 0, Math.PI * 2);
      ctx.fill();
    }

    const grainCount = Math.max(24, Math.min(420, Math.round(cssW * 0.32)));
    for (let i = 0; i < grainCount; i++) {
      const idx = Math.floor(rnd() * ptsTop.length);
      const gx = ptsTop[idx][0] + (rnd() - 0.5) * 2;
      const gy = ptsTop[idx][1] + rnd() * Math.max(1, ptsBot[idx][1] - ptsTop[idx][1]);
      const gr = 0.55 + rnd() * 1.1;
      ctx.fillStyle = rnd() > 0.35
        ? `rgba(255, 255, 255, ${(0.38 + rnd() * 0.52).toFixed(2)})`
        : `rgba(186, 220, 248, ${(0.28 + rnd() * 0.36).toFixed(2)})`;
      ctx.beginPath();
      ctx.arc(gx, gy, gr, 0, Math.PI * 2);
      ctx.fill();
    }
    ctx.restore();

    // 3. Sunlit upper rim frost highlight
    ctx.save();
    ctx.strokeStyle = 'rgba(255, 255, 255, 0.88)';
    ctx.lineWidth = 0.9;
    ctx.beginPath();
    ctx.moveTo(ptsTop[0][0], ptsTop[0][1] + 0.4);
    for (let i = 1; i < ptsTop.length; i++) ctx.lineTo(ptsTop[i][0], ptsTop[i][1] + 0.4);
    ctx.stroke();
    ctx.restore();

    // 4. Slender translucent glass icicles (Hero Banner)
    if (cfg.icicles && cssW >= 400) {
      const icCount = Math.min(7, Math.max(5, Math.round(cssW / 210)));
      for (let k = 0; k < icCount; k++) {
        const frac = (k + 0.5 + (rnd() - 0.5) * 0.32) / icCount;
        const ix = cssW * (0.07 + frac * 0.86);
        const idx = Math.min(ptsBot.length - 1, Math.max(0, Math.round((ix / cssW) * (ptsBot.length - 1))));
        const topY = Math.max(3, ptsBot[idx][1] - 1.5);
        const len = 7 + rnd() * 9;
        const tipY = Math.min(cssH - 1.5, topY + len);
        const bw = 1.4 + rnd() * 0.9;

        ctx.save();
        ctx.shadowColor = 'rgba(7, 16, 34, 0.32)';
        ctx.shadowBlur = 2;
        ctx.shadowOffsetY = 0.8;
        const ig = ctx.createLinearGradient(ix, topY, ix, tipY);
        ig.addColorStop(0, 'rgba(236, 248, 255, 0.82)');
        ig.addColorStop(0.55, 'rgba(205, 236, 255, 0.48)');
        ig.addColorStop(1, 'rgba(186, 230, 253, 0.16)');
        ctx.fillStyle = ig;
        ctx.beginPath();
        ctx.moveTo(ix - bw, topY);
        ctx.quadraticCurveTo(ix - bw * 0.52, topY + len * 0.55, ix - 0.55, tipY - 0.8);
        ctx.arc(ix, tipY - 0.8, 0.55, Math.PI, 0, true);
        ctx.quadraticCurveTo(ix + bw * 0.52, topY + len * 0.55, ix + bw, topY);
        ctx.closePath();
        ctx.fill();
        ctx.restore();

        ctx.strokeStyle = 'rgba(255, 255, 255, 0.68)';
        ctx.lineWidth = 0.65;
        ctx.beginPath();
        ctx.moveTo(ix - bw * 0.42, topY + 0.8);
        ctx.quadraticCurveTo(ix - bw * 0.18, topY + len * 0.5, ix - 0.12, tipY - 1.8);
        ctx.stroke();
      }
    }

    el.appendChild(c);
  }

  function clearSeasonalOrnaments() {
    document.querySelectorAll('.mf-seasonal-ornament').forEach(n => n.remove());
    document.querySelectorAll('[data-mf-ornament-mounted]').forEach(el => el.removeAttribute('data-mf-ornament-mounted'));
  }

  function mountSeasonalOrnaments() {
    clearSeasonalOrnaments();
    if (getActiveSeason() !== 'christmas') return;
    const slots = [
      [document.getElementById('heroCard'), 'hero-banner', { top: 0, insetX: 14, height: 30, baseY: 7.5, moundAmp: 4.5, icicles: true }],
      [document.getElementById('seasonalBannerCard'), 'seasonal-banner', { top: 0, insetX: 14, height: 28, baseY: 7, moundAmp: 4.2, icicles: true }],
      [document.getElementById('btnHeroPlay'), 'btn-watch-now', { top: -5, insetX: 8, height: 14, baseY: 7.5, moundAmp: 3.2, icicles: false }],
      [document.getElementById('btnRandomSeason'), 'btn-random-season', { top: -5, insetX: 8, height: 14, baseY: 7.5, moundAmp: 3.2, icicles: false }],
      [document.getElementById('btnRandomMovie'), 'btn-random', { top: -4, insetX: 4, height: 12, baseY: 6.5, moundAmp: 2.5, icicles: false }],
      [document.getElementById('btnDetailPlay'), 'btn-detail-play', { top: -5, insetX: 8, height: 14, baseY: 7.5, moundAmp: 3.2, icicles: false }]
    ];
    for (const [el, slotId, cfg] of slots) {
      if (!el) continue;
      el.setAttribute('data-mf-ornament-mounted', slotId);
      renderSnowCapCanvas(el, slotId, cfg);
    }
  }

  const SeasonalParticles = (() => {
    let canvas = null, ctx = null, rafId = 0, w = 0, h = 0, dpr = 1;
    let lastTime = 0, lastSeason = '';
    const flakes = [];
    const bursts = [];
    let fwTimer = 0;

    function makeSprite(size, drawFn) {
      const c = document.createElement('canvas');
      c.width = c.height = size;
      const g = c.getContext('2d');
      if (g) drawFn(g, size);
      return c;
    }

    const snowSprites = (() => {
      const outer = 'rgba(220,238,255,0)';
      const far = makeSprite(16, (g, s) => {
        const r = s / 2, grad = g.createRadialGradient(r, r, 0, r, r, r);
        grad.addColorStop(0, 'rgba(255,255,255,0.94)');
        grad.addColorStop(0.35, 'rgba(220,238,255,0.42)');
        grad.addColorStop(1, outer);
        g.fillStyle = grad; g.fillRect(0, 0, s, s);
      });
      const mid = makeSprite(32, (g) => {
        for (const [cx, cy, rad, str] of [[16, 15, 11, 0.85], [13.5, 17, 9, 0.62], [18.5, 16.5, 8.8, 0.6]]) {
          const grad = g.createRadialGradient(cx, cy, 0, cx, cy, rad);
          grad.addColorStop(0, `rgba(255,255,255,${str})`);
          grad.addColorStop(0.45, `rgba(218,236,255,${str * 0.45})`);
          grad.addColorStop(1, outer);
          g.fillStyle = grad; g.beginPath(); g.arc(cx, cy, rad, 0, Math.PI * 2); g.fill();
        }
      });
      const special = makeSprite(32, (g, s) => {
        const c = s / 2;
        g.save(); g.translate(c, c); g.strokeStyle = 'rgba(248,252,255,0.9)'; g.lineCap = 'round'; g.lineWidth = 1.3;
        for (let i = 0; i < 6; i++) {
          g.rotate(Math.PI / 3); g.beginPath(); g.moveTo(0, 0); g.lineTo(0, -11);
          g.moveTo(0, -5.5); g.lineTo(-3, -8.2); g.moveTo(0, -5.5); g.lineTo(3, -8.2); g.stroke();
        }
        g.restore();
      });
      const bokeh = makeSprite(64, (g, s) => {
        const r = s / 2, grad = g.createRadialGradient(r, r, 0, r, r, r);
        grad.addColorStop(0, 'rgba(255,255,255,0.32)');
        grad.addColorStop(0.45, 'rgba(220,238,255,0.14)');
        grad.addColorStop(1, outer);
        g.fillStyle = grad; g.fillRect(0, 0, s, s);
      });
      return { far, mid, special, bokeh };
    })();

    function isUiOverlayBlocking() {
      if (document.body.classList.contains('player-open')) return true;
      if (playerCtrl && playerCtrl.isOpen()) return true;
      const pr = document.getElementById('playerRoot');
      if (pr && pr.childElementCount > 0) return true;
      const mr = document.getElementById('modalRoot');
      if (mr && mr.childElementCount > 0) return true;
      return false;
    }

    function ensureCanvas() {
      if (!canvas) {
        canvas = document.getElementById('seasonalParticlesCanvas');
        if (!canvas) {
          canvas = document.createElement('canvas');
          canvas.id = 'seasonalParticlesCanvas';
          canvas.className = 'seasonal-particles-canvas';
          canvas.setAttribute('aria-hidden', 'true');
          document.body.appendChild(canvas);
        }
        ctx = canvas.getContext('2d');
        resize();
        window.addEventListener('resize', resize, { passive: true });
      }
    }

    function resize() {
      if (!canvas || !ctx) return;
      dpr = Math.min(window.devicePixelRatio || 1, 2);
      w = window.innerWidth;
      h = window.innerHeight;
      canvas.width = Math.round(w * dpr);
      canvas.height = Math.round(h * dpr);
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    }

    function spawnFirework(W, H, immediate) {
      const palettes = [['#fef08a', '#f59e0b'], ['#7dd3fc', '#38bdf8'], ['#fda4af', '#f43f5e'], ['#ffffff', '#fde047']];
      const pal = palettes[Math.floor(Math.random() * palettes.length)];
      const tx = W * (0.14 + Math.random() * 0.72);
      const ty = H * (0.16 + Math.random() * 0.32);
      if (immediate) {
        const count = 16;
        const sparks = [];
        for (let i = 0; i < count; i++) {
          const ang = (i / count) * Math.PI * 2 + (Math.random() - 0.5) * 0.16;
          const spd = 60 + Math.random() * 100;
          sparks.push({ x: tx, y: ty, px: tx, py: ty, vx: Math.cos(ang) * spd, vy: Math.sin(ang) * spd, life: 0.2 + Math.random() * 0.25, maxLife: 1.15 + Math.random() * 0.35, col: pal[i % 2] });
        }
        bursts.push({ state: 'exploded', sparks });
      } else {
        bursts.push({ state: 'rocket', x: tx + (Math.random() - 0.5) * 70, y: H + 10, tx, ty, vy: -(340 + Math.random() * 110), pal });
      }
    }

    function createItem(season, layer, randomPos) {
      const W = w || window.innerWidth, H = h || window.innerHeight;
      const p = {
        layer,
        x: Math.random() * W,
        y: randomPos ? Math.random() * H : -24,
        phase: Math.random() * Math.PI * 2,
        angle: Math.random() * Math.PI * 2,
        pitch: Math.random() * Math.PI * 2,
        pitchSpd: 1.3 + Math.random() * 1.6,
        spin: (Math.random() - 0.5) * 1.0,
        swayAmp: 10 + Math.random() * 14,
        swayFreq: 0.5 + Math.random() * 0.7,
        vx: (Math.random() - 0.45) * 14,
        vy: 20 + Math.random() * 18,
        size: layer === 0 ? 3.8 + Math.random() * 2.4 : layer === 2 ? 14 + Math.random() * 9 : 7.5 + Math.random() * 4.5,
        alpha: layer === 0 ? 0.28 : layer === 2 ? 0.18 : 0.62 + Math.random() * 0.2,
        kind: layer === 0 ? 'far' : layer === 2 ? 'bokeh' : (Math.random() < 0.35 ? 'special' : 'mid'),
        colorIdx: Math.random() < 0.5 ? 0 : 1,
        role: season
      };
      if (season === 'midautumn') {
        const isFirefly = layer === 0 || (layer === 1 && Math.random() < 0.55);
        p.role = isFirefly ? 'firefly' : 'lantern';
        p.size = isFirefly ? 3.2 + Math.random() * 2.2 : (layer === 2 ? 20 + Math.random() * 8 : 13 + Math.random() * 5);
        p.vy = isFirefly ? -(7 + Math.random() * 11) : -(15 + Math.random() * 15);
        p.y = randomPos ? Math.random() * H : H + 30;
        p.swayAmp = isFirefly ? 22 + Math.random() * 18 : 8 + Math.random() * 8;
      } else if (season === 'hungkings') {
        p.role = 'templedust';
        p.y = randomPos ? Math.random() * H : H + 24;
        p.vy = -(10 + Math.random() * 14);
        p.vx = (Math.random() - 0.5) * 8;
        p.size = layer === 2 ? 13 + Math.random() * 9 : 4 + Math.random() * 4;
        p.alpha = layer === 2 ? 0.15 : 0.48;
      } else if (season === 'halloween') {
        p.role = (layer === 1 && Math.random() < 0.22) ? 'bat' : (layer === 2 ? 'fog' : 'ember');
        if (p.role === 'bat') {
          p.x = randomPos ? Math.random() * W : -36;
          p.y = H * (0.12 + Math.random() * 0.42);
          p.vx = (Math.random() < 0.5 ? 1 : -1) * (50 + Math.random() * 34);
          if (p.vx < 0 && !randomPos) p.x = W + 36;
          p.vy = (Math.random() - 0.5) * 12;
          p.size = 12 + Math.random() * 5;
        } else if (p.role === 'fog') {
          p.y = H * (0.64 + Math.random() * 0.32);
          p.vx = (Math.random() - 0.5) * 12;
          p.vy = -(3 + Math.random() * 4);
          p.size = 40 + Math.random() * 28;
        } else {
          p.y = randomPos ? Math.random() * H : H + 20;
          p.vy = -(22 + Math.random() * 20);
          p.size = 2.4 + Math.random() * 2.4;
        }
      } else if (season === 'reunification') {
        p.role = 'confetti';
        p.vy = 30 + Math.random() * 30;
        p.size = 7.5 + Math.random() * 4.5;
      } else if (season === 'nationalday') {
        p.role = layer === 2 ? 'starburst' : 'lotuspetal';
        p.y = randomPos ? Math.random() * H : H + 26;
        p.vy = p.role === 'starburst' ? -(8 + Math.random() * 8) : -(17 + Math.random() * 17);
        p.size = p.role === 'starburst' ? 12 + Math.random() * 7 : 7.5 + Math.random() * 4;
      } else if (season === 'tet' || season === 'valentine') {
        p.role = (season === 'valentine' && layer === 2) ? 'heartbokeh' : season;
        if (p.role === 'heartbokeh') {
          p.y = randomPos ? Math.random() * H : H + 24;
          p.vy = -(15 + Math.random() * 13);
          p.size = 11 + Math.random() * 6;
        } else {
          p.vy = 20 + Math.random() * 18;
          p.size = layer === 1 && Math.random() < 0.32 ? 10.5 + Math.random() * 4 : 7.5 + Math.random() * 3.5;
        }
      }
      return p;
    }

    function populate(season) {
      flakes.length = 0;
      bursts.length = 0;
      fwTimer = 0;
      const W = w || window.innerWidth, H = h || window.innerHeight;
      if (season === 'newyear') {
        spawnFirework(W, H, true);
        spawnFirework(W, H, true);
        return;
      }
      const total = season === 'hungkings' ? 12 : 22;
      const farC = Math.round(total * 0.42);
      const bokehC = Math.max(2, Math.round(total * 0.16));
      const midC = Math.max(0, total - farC - bokehC);
      for (let i = 0; i < farC; i++) flakes.push(createItem(season, 0, true));
      for (let i = 0; i < midC; i++) flakes.push(createItem(season, 1, true));
      for (let i = 0; i < bokehC; i++) flakes.push(createItem(season, 2, true));
    }

    function drawFrame(dt, t, season) {
      if (season === 'newyear') {
        fwTimer -= dt;
        if (fwTimer <= 0 && bursts.length < 3) {
          spawnFirework(w, h, false);
          fwTimer = 1.75;
        }
        for (let bi = bursts.length - 1; bi >= 0; bi--) {
          const b = bursts[bi];
          if (b.state === 'rocket') {
            const py = b.y;
            b.y += b.vy * dt;
            ctx.save();
            ctx.strokeStyle = b.pal[0];
            ctx.lineWidth = 2;
            ctx.globalAlpha = 0.85;
            ctx.beginPath(); ctx.moveTo(b.x, py); ctx.lineTo(b.x, b.y); ctx.stroke();
            ctx.restore();
            if (b.y <= b.ty) {
              const cnt = 18;
              b.state = 'exploded';
              b.sparks = [];
              for (let i = 0; i < cnt; i++) {
                const ang = (i / cnt) * Math.PI * 2 + (Math.random() - 0.5) * 0.14;
                const spd = 60 + Math.random() * 100;
                b.sparks.push({ x: b.x, y: b.y, px: b.x, py: b.y, vx: Math.cos(ang) * spd, vy: Math.sin(ang) * spd, life: 0, maxLife: 1.1 + Math.random() * 0.4, col: b.pal[i % 2] });
              }
            }
          } else {
            let alive = 0;
            for (const sp of b.sparks) {
              sp.life += dt;
              if (sp.life >= sp.maxLife) continue;
              alive++;
              sp.px = sp.x; sp.py = sp.y;
              sp.vx *= Math.pow(0.28, dt);
              sp.vy = sp.vy * Math.pow(0.32, dt) + 90 * dt;
              sp.x += sp.vx * dt;
              sp.y += sp.vy * dt;
              const fade = 1 - sp.life / sp.maxLife;
              ctx.save();
              ctx.globalAlpha = Math.max(0, fade * 0.86);
              ctx.strokeStyle = sp.col;
              ctx.lineWidth = 1.8 * fade + 0.5;
              ctx.beginPath(); ctx.moveTo(sp.px, sp.py); ctx.lineTo(sp.x, sp.y); ctx.stroke();
              ctx.fillStyle = '#ffffff';
              ctx.beginPath(); ctx.arc(sp.x, sp.y, 1.3 * fade + 0.3, 0, Math.PI * 2); ctx.fill();
              ctx.restore();
            }
            if (!alive) bursts.splice(bi, 1);
          }
        }
        return;
      }

      const windBase = Math.sin(t * 0.28) * 12 + Math.sin(t * 0.72 + 1.1) * 5;
      for (const f of flakes) {
        const flutter = Math.sin(t * f.swayFreq + f.phase) * f.swayAmp;
        f.x += (f.vx + (f.role === 'bat' ? 0 : windBase * 0.6 + flutter)) * dt;
        f.y += f.vy * dt;
        f.angle += f.spin * dt;
        f.pitch += f.pitchSpd * dt;

        if (f.role === 'bat') {
          if (f.vx > 0 && f.x > w + 40) { f.x = -40; f.y = h * (0.12 + Math.random() * 0.4); }
          else if (f.vx < 0 && f.x < -40) { f.x = w + 40; f.y = h * (0.12 + Math.random() * 0.4); }
        } else {
          if (f.vy >= 0 && f.y > h + 30) { f.y = -24; f.x = Math.random() * w; }
          else if (f.vy < 0 && f.y < -40) { f.y = h + 30; f.x = Math.random() * w; }
          if (f.x > w + 40) f.x = -35; else if (f.x < -40) f.x = w + 35;
        }

        const shimmer = 0.75 + 0.25 * Math.sin(t * 2.4 + f.phase);
        ctx.save();
        ctx.globalAlpha = Math.max(0, Math.min(1, f.alpha * shimmer));

        if (season === 'christmas') {
          const sp = snowSprites[f.kind] || snowSprites.mid;
          ctx.translate(f.x, f.y);
          ctx.rotate(f.angle);
          ctx.drawImage(sp, -f.size / 2, -f.size / 2, f.size, f.size);
        } else if (f.role === 'lantern') {
          ctx.translate(f.x, f.y);
          ctx.rotate(Math.sin(t * 1.4 + f.phase) * 0.08);
          const s = f.size;
          const lg = ctx.createRadialGradient(0, s * 0.25, 1, 0, 0, s * 1.4);
          lg.addColorStop(0, 'rgba(254,240,138,0.52)');
          lg.addColorStop(0.5, 'rgba(245,158,11,0.16)');
          lg.addColorStop(1, 'rgba(245,158,11,0)');
          ctx.fillStyle = lg; ctx.beginPath(); ctx.arc(0, 0, s * 1.4, 0, Math.PI * 2); ctx.fill();
          ctx.fillStyle = '#ea580c';
          ctx.beginPath();
          ctx.moveTo(-s * 0.42, -s * 0.55); ctx.quadraticCurveTo(0, -s * 0.72, s * 0.42, -s * 0.55);
          ctx.lineTo(s * 0.26, s * 0.52); ctx.lineTo(-s * 0.26, s * 0.52); ctx.closePath(); ctx.fill();
          ctx.fillStyle = '#fef9c3'; ctx.beginPath(); ctx.arc(0, s * 0.28, s * 0.16, 0, Math.PI * 2); ctx.fill();
        } else if (f.role === 'firefly') {
          const pulse = 0.45 + 0.55 * Math.max(0, Math.sin(t * 4 + f.phase));
          ctx.globalAlpha = pulse * 0.85;
          const fg = ctx.createRadialGradient(f.x, f.y, 0, f.x, f.y, f.size * 3.2);
          fg.addColorStop(0, '#fef9c3'); fg.addColorStop(0.35, 'rgba(250,204,21,0.5)'); fg.addColorStop(1, 'rgba(250,204,21,0)');
          ctx.fillStyle = fg; ctx.beginPath(); ctx.arc(f.x, f.y, f.size * 3.2, 0, Math.PI * 2); ctx.fill();
        } else if (f.role === 'templedust') {
          const tg = ctx.createRadialGradient(f.x, f.y, 0, f.x, f.y, f.size * 2.2);
          tg.addColorStop(0, '#fde68a'); tg.addColorStop(0.45, 'rgba(217,119,6,0.35)'); tg.addColorStop(1, 'rgba(217,119,6,0)');
          ctx.fillStyle = tg; ctx.beginPath(); ctx.arc(f.x, f.y, f.size * 2.2, 0, Math.PI * 2); ctx.fill();
        } else if (f.role === 'bat') {
          ctx.translate(f.x, f.y); if (f.vx < 0) ctx.scale(-1, 1);
          const flap = Math.sin(t * 11 + f.phase) * 0.55;
          ctx.fillStyle = '#0f051d'; ctx.strokeStyle = 'rgba(249,115,22,0.5)'; ctx.lineWidth = 0.8;
          ctx.beginPath(); ctx.moveTo(0, -2);
          ctx.quadraticCurveTo(-f.size * 0.55, -f.size * (0.4 + flap), -f.size, -f.size * flap * 0.5);
          ctx.quadraticCurveTo(-f.size * 0.45, f.size * 0.2, 0, f.size * 0.25);
          ctx.quadraticCurveTo(f.size * 0.45, f.size * 0.2, f.size, -f.size * flap * 0.5);
          ctx.quadraticCurveTo(f.size * 0.55, -f.size * (0.4 + flap), 0, -2);
          ctx.fill(); ctx.stroke();
        } else if (f.role === 'fog') {
          const mg = ctx.createRadialGradient(f.x, f.y, 4, f.x, f.y, f.size);
          mg.addColorStop(0, 'rgba(139,92,246,0.14)'); mg.addColorStop(1, 'rgba(139,92,246,0)');
          ctx.fillStyle = mg; ctx.beginPath(); ctx.arc(f.x, f.y, f.size, 0, Math.PI * 2); ctx.fill();
        } else if (f.role === 'ember') {
          ctx.fillStyle = f.colorIdx ? '#fb923c' : '#fef08a';
          ctx.beginPath(); ctx.arc(f.x, f.y, f.size * 0.55, 0, Math.PI * 2); ctx.fill();
        } else if (f.role === 'confetti') {
          ctx.translate(f.x, f.y); ctx.rotate(f.angle); ctx.scale(Math.cos(f.pitch), 1);
          ctx.fillStyle = f.colorIdx ? '#fde047' : '#ef4444';
          ctx.fillRect(-f.size * 0.5, -f.size * 0.24, f.size, f.size * 0.48);
        } else if (f.role === 'lotuspetal') {
          ctx.translate(f.x, f.y); ctx.rotate(f.angle);
          ctx.fillStyle = f.colorIdx ? '#fef08a' : '#fda4af';
          ctx.beginPath(); ctx.moveTo(0, -f.size);
          ctx.quadraticCurveTo(f.size * 0.65, 0, 0, f.size * 0.8);
          ctx.quadraticCurveTo(-f.size * 0.65, 0, 0, -f.size); ctx.fill();
        } else if (f.role === 'starburst') {
          ctx.translate(f.x, f.y); ctx.strokeStyle = '#fde047'; ctx.lineWidth = 1.3;
          for (let k = 0; k < 4; k++) { ctx.rotate(Math.PI / 4); ctx.beginPath(); ctx.moveTo(0, -f.size * 0.42); ctx.lineTo(0, f.size * 0.42); ctx.stroke(); }
        } else if (f.role === 'heartbokeh') {
          ctx.translate(f.x, f.y); const s = f.size * 0.55;
          ctx.fillStyle = 'rgba(251,113,133,0.4)';
          ctx.beginPath(); ctx.moveTo(0, s * 0.8);
          ctx.bezierCurveTo(-s, s * 0.1, -s, -s * 0.8, 0, -s * 0.35);
          ctx.bezierCurveTo(s, -s * 0.8, s, s * 0.1, 0, s * 0.8); ctx.fill();
        } else {
          ctx.translate(f.x, f.y); ctx.rotate(f.angle);
          ctx.scale(1, 0.35 + 0.65 * Math.abs(Math.cos(f.pitch)));
          if (season === 'tet' && f.kind === 'special') {
            ctx.fillStyle = f.colorIdx ? '#fde047' : '#fda4af';
            for (let k = 0; k < 5; k++) {
              ctx.rotate((Math.PI * 2) / 5);
              ctx.beginPath(); ctx.ellipse(0, -f.size * 0.42, f.size * 0.22, f.size * 0.36, 0, 0, Math.PI * 2); ctx.fill();
            }
            ctx.fillStyle = '#dc2626'; ctx.beginPath(); ctx.arc(0, 0, 1.6, 0, Math.PI * 2); ctx.fill();
          } else {
            ctx.fillStyle = season === 'valentine' ? (f.colorIdx ? '#fb7185' : '#e11d48') : (f.colorIdx ? '#fef08a' : '#fda4af');
            ctx.beginPath(); ctx.ellipse(0, 0, f.size * 0.36, f.size * 0.68, 0.2, 0, Math.PI * 2); ctx.fill();
          }
        }
        ctx.restore();
      }
    }

    function tick(now) {
      rafId = 0;
      const season = getActiveSeason();
      if (!season || document.hidden || isUiOverlayBlocking()) {
        if (canvas) canvas.classList.add('is-hidden');
        if (ctx) ctx.clearRect(0, 0, w, h);
        return;
      }
      if (canvas) canvas.classList.remove('is-hidden');
      const dt = Math.min((now - lastTime) / 1000, 0.05);
      lastTime = now;
      ctx.clearRect(0, 0, w, h);
      drawFrame(dt, now * 0.001, season);
      rafId = requestAnimationFrame(tick);
    }

    function sync() {
      ensureCanvas();
      const season = getActiveSeason();
      if (!season || isUiOverlayBlocking()) {
        if (rafId) { cancelAnimationFrame(rafId); rafId = 0; }
        if (canvas) canvas.classList.add('is-hidden');
        if (ctx) ctx.clearRect(0, 0, w, h);
        if (!season) { flakes.length = 0; bursts.length = 0; lastSeason = ''; }
        return;
      }
      if (canvas) canvas.classList.remove('is-hidden');
      if (lastSeason !== season || (season !== 'newyear' && flakes.length === 0)) {
        lastSeason = season;
        populate(season);
      }
      if (!rafId) {
        lastTime = performance.now();
        rafId = requestAnimationFrame(tick);
      }
    }

    return { sync };
  })();

  function syncSeasonalParticles() {
    SeasonalParticles.sync();
  }

  function mountLoopCarousel(gridEl, opts = {}) {
    if (!gridEl || gridEl.dataset.mfLoopBusy === '1') return;
    if (gridEl.querySelector(':scope > .mf-loop-shell')) return;
    const cards = Array.from(gridEl.querySelectorAll(':scope > .movie-card'));
    if (!cards.length) return;
    if (opts.expanded) {
      gridEl.classList.remove('mf-loop-active');
      return;
    }

    gridEl.dataset.mfLoopBusy = '1';
    try {
      const n = cards.length;
      const shell = document.createElement('div');
      shell.className = 'mf-loop-shell';
      const viewport = document.createElement('div');
      viewport.className = 'mf-loop-viewport';
      const track = document.createElement('div');
      track.className = 'mf-loop-track';

      const canLoop = n >= 2;
      const cloneCount = canLoop ? Math.min(Math.max(n, 6), 8) : 0;
      const headClones = [];
      const tailClones = [];
      if (canLoop) {
        for (let i = 0; i < cloneCount; i++) {
          const srcHead = cards[(((i - cloneCount) % n) + n) % n];
          const ch = srcHead.cloneNode(true);
          ch.setAttribute('data-mf-clone', '1');
          headClones.push(ch);

          const srcTail = cards[i % n];
          const ct = srcTail.cloneNode(true);
          ct.setAttribute('data-mf-clone', '1');
          tailClones.push(ct);
        }
      }

      headClones.forEach(el => track.appendChild(el));
      cards.forEach(el => track.appendChild(el));
      tailClones.forEach(el => track.appendChild(el));
      viewport.appendChild(track);
      shell.appendChild(viewport);

      const prevBtn = document.createElement('button');
      prevBtn.type = 'button';
      prevBtn.className = 'mf-loop-arrow is-prev';
      prevBtn.setAttribute('aria-label', 'Trước');
      prevBtn.title = 'Trước';
      prevBtn.innerHTML = svgIcon('chevLeft', 16);

      const nextBtn = document.createElement('button');
      nextBtn.type = 'button';
      nextBtn.className = 'mf-loop-arrow is-next';
      nextBtn.setAttribute('aria-label', 'Tiếp');
      nextBtn.title = 'Tiếp';
      nextBtn.innerHTML = svgIcon('chevRight', 16);

      if (canLoop) {
        shell.appendChild(prevBtn);
        shell.appendChild(nextBtn);
      }

      gridEl.innerHTML = '';
      gridEl.classList.add('mf-loop-active');
      gridEl.appendChild(shell);

      let idx = 0;
      let animTimer = null;

      const getStride = () => {
        const items = track.children;
        if (items.length >= 2) {
          const delta = items[1].offsetLeft - items[0].offsetLeft;
          if (delta > 0) return delta;
        }
        const first = items[0];
        return first ? (first.offsetWidth + 12) : 160;
      };

      const applyPos = (pos, animate) => {
        const stride = getStride();
        track.style.transition = animate ? 'transform 0.44s cubic-bezier(0.22, 1, 0.36, 1)' : 'none';
        track.style.transform = `translate3d(${-((cloneCount + pos) * stride)}px, 0, 0)`;
        if (!animate) void track.offsetHeight;
      };

      const normalize = () => {
        if (animTimer) { clearTimeout(animTimer); animTimer = null; }
        idx = ((idx % n) + n) % n;
        applyPos(idx, false);
      };

      const stepBy = (delta) => {
        if (!canLoop) return;
        if (idx < 0 || idx >= n) normalize();
        idx += delta;
        applyPos(idx, true);
        if (animTimer) clearTimeout(animTimer);
        animTimer = setTimeout(() => {
          if (idx < 0 || idx >= n) normalize();
        }, 470);
      };

      track.addEventListener('transitionend', (ev) => {
        if (ev.target !== track || ev.propertyName !== 'transform') return;
        if (idx < 0 || idx >= n) normalize();
      });

      const getStepSize = () => {
        const w = window.innerWidth;
        if (w >= 1100) return Math.min(2, Math.max(1, n - 1));
        return 1;
      };

      prevBtn.addEventListener('click', (e) => { e.stopPropagation(); stepBy(-getStepSize()); });
      nextBtn.addEventListener('click', (e) => { e.stopPropagation(); stepBy(getStepSize()); });

      if (typeof ResizeObserver === 'function') {
        const ro = new ResizeObserver(() => {
          if (!document.body.contains(shell)) { ro.disconnect(); return; }
          applyPos(((idx % n) + n) % n, false);
        });
        ro.observe(viewport);
      }
      requestAnimationFrame(() => applyPos(0, false));
    } finally {
      gridEl.dataset.mfLoopBusy = '0';
    }
  }

  function mountSeasonalCarousels() {
    const seasonalGrid = document.getElementById('seasonalGrid');
    if (seasonalGrid) {
      mountLoopCarousel(seasonalGrid, { expanded: state.seasonal.expanded });
    }
    const recGrid = document.getElementById('recommendedGrid');
    if (recGrid) {
      mountLoopCarousel(recGrid, { expanded: false });
    }
  }

  function pickRandomSeasonalMovie() {
    const movies = (state.seasonal.movies || []).filter(m => !isBlocked(m.slug));
    if (!movies.length) return;
    const pool = movies.length > 1 ? movies.filter(m => m.slug !== state.seasonal.lastRandomSlug) : movies;
    const picked = pool[Math.floor(Math.random() * pool.length)];
    if (!picked || !picked.slug) return;
    state.seasonal.lastRandomSlug = picked.slug;
    openDetail(picked.slug);
  }

  function seasonalBannerHtml(season, visSeasonal) {
    const meta = SEASON_META[season];
    if (!meta || !visSeasonal.length) return '';
    const sceneMarkup = SEASON_SCENES_960[season] || '';
    const maskedScene = sceneMarkup
      ? `<defs><linearGradient id="mfBannerFadeG" x1="0" y1="0" x2="1" y2="0"><stop offset="0%" stop-color="#000"/><stop offset="16%" stop-color="#fff"/><stop offset="100%" stop-color="#fff"/></linearGradient><mask id="mfBannerFadeM"><rect x="0" y="0" width="960" height="240" fill="url(#mfBannerFadeG)"/></mask></defs><g mask="url(#mfBannerFadeM)">${sceneMarkup}</g>`
      : '';
    const expanded = Boolean(state.seasonal.expanded);
    return `
      <section class="mf-seasonal-section" id="mfSeasonalSection">
        <div class="mf-seasonal-banner-card" id="seasonalBannerCard">
          <svg class="mf-seasonal-banner-bg" viewBox="0 0 960 240" preserveAspectRatio="xMaxYMid meet" aria-hidden="true">${maskedScene}</svg>
          <div class="mf-seasonal-rail-head">
            <div>
              <div class="mf-seasonal-badge">${esc(meta.badge)}</div>
              <h3 class="mf-seasonal-title-row">
                <span class="mf-seasonal-title-bar"></span>
                <span>${esc(meta.title)}</span>
              </h3>
              <div class="mf-seasonal-desc">${esc(meta.desc)}</div>
            </div>
            <div class="mf-seasonal-actions">
              <button type="button" class="btn-glass" id="btnSeasonalToggleAll" style="border-color:rgba(var(--accent-rgb,229,72,46),0.45)">
                <span>${expanded ? 'Thu gọn 1 hàng' : `Xem tất cả (${visSeasonal.length})`}</span>
              </button>
              <button type="button" class="btn-accent" id="btnRandomSeason">
                ${svgIcon('dice', 14)}
                <span>${esc(meta.randomLabel)}</span>
              </button>
            </div>
          </div>
        </div>
        <div class="movie-grid" id="seasonalGrid">${visSeasonal.map(movieCardHtml).join('')}</div>
      </section>`;
  }

  function renderDiscover() {
    const visibleHero = state.heroMovies.filter(m => !isBlocked(m.slug));
    const featured = visibleHero.slice(0, 5);
    if (state.heroIdx >= featured.length) state.heroIdx = 0;
    const hero = featured[state.heroIdx] || featured[0];
    if (hero) setAmbientUrl(resolveImg(hero.poster_url || hero.thumb_url));

    let html = `<div class="chips-row">`;
    for (const c of CATEGORIES) {
      html += `<button class="chip cat-chip ${state.category === c.id ? 'active' : ''}" data-cat="${c.id}">${esc(c.label)}</button>`;
    }
    html += `</div>`;

    if (state.category === 'all') {
      html += heroBannerHtml(featured);

      const activeSeason = getActiveSeason();
      const visSeasonal = activeSeason ? (state.seasonal.movies || []).filter(m => !isBlocked(m.slug)).slice(0, 36) : [];
      if (activeSeason && visSeasonal.length) {
        html += seasonalBannerHtml(activeSeason, visSeasonal);
      }

      html += renderUpcomingHomeSection();

      const history = state.history.filter(visibleLibraryItem);
      if (history.length > 0) {
        const histCards = history.slice(0, 12).map(h => `
          <div class="movie-card" data-slug="${esc(h.slug)}">
            <div class="poster-wrap">
              <img loading="lazy" decoding="async" src="${esc(resolveImg(h.poster) || IMG_FALLBACK_SVG)}" alt="" />
              <span class="poster-badge">${esc(h.episodeName || 'Tập 1')}</span>
            </div>
            <div class="movie-name">${esc(h.name || h.slug)}</div>
            <div class="movie-meta">Xem tiếp</div>
          </div>`).join('');
        html += railSectionHtml('Tiếp tục xem', histCards, 'railHistory');
      }

      const visRecommended = (state.recommendedMovies || []).filter(m => !isBlocked(m.slug));
      if (visRecommended.length > 0) {
        html += `
          <div class="section-hdr"><h3 class="section-title">Đề xuất cho bạn</h3></div>
          <div class="movie-grid" id="recommendedGrid">${visRecommended.map(movieCardHtml).join('')}</div>`;
      }

      const rails = [
        ['Phim bộ mới', state.seriesMovies, 'railSeries'],
        ['Phim lẻ tuyển chọn', state.singleMovies, 'railSingle'],
        ['Hoạt hình & Anime', state.animeMovies, 'railAnime']
      ];
      for (const [title, list, id] of rails) {
        const vis = (list || []).filter(m => !isBlocked(m.slug)).slice(0, 14);
        if (!vis.length) continue;
        html += railSectionHtml(title, vis.map(movieCardHtml).join(''), id);
      }

      html += `<div class="section-hdr"><h3 class="section-title">Mới cập nhật</h3></div><div class="movie-grid" id="discoverGrid">${visibleHero.map(movieCardHtml).join('')}</div>`;
      if (state.discoverHasMore) {
        html += `<div class="load-more-wrap"><button class="btn-glass" id="btnLoadMoreDiscover" ${state.discoverLoadingMore ? 'disabled' : ''}>${state.discoverLoadingMore ? 'Đang tải...' : 'Tải thêm phim'}</button></div>`;
      }
    } else {
      const catLabel = CATEGORIES.find(c => c.id === state.category)?.label || '';
      const list = state.filteredMovies.filter(m => !isBlocked(m.slug));
      html += `<div class="section-hdr"><h3 class="section-title">${esc(catLabel)}</h3></div>`;
      html += list.length
        ? `<div class="movie-grid" id="categoryGrid">${list.map(movieCardHtml).join('')}</div>`
        : `<div class="glass-box">Đang tải danh sách...</div>`;
      if (list.length && state.categoryHasMore) {
        html += `<div class="load-more-wrap"><button class="btn-glass" id="btnLoadMoreCat" ${state.categoryLoadingMore ? 'disabled' : ''}>${state.categoryLoadingMore ? 'Đang tải...' : 'Tải thêm phim'}</button></div>`;
      }
    }

    return html;
  }

  // ==================== UPCOMING RELEASES & REMINDERS ====================
  function resolveUpcomingImg(raw) {
    const s = String(raw || '').trim();
    if (!s || s === '/app-icon-512.png' || s === '/app-icon-192.png') return IMG_FALLBACK_SVG;
    if (s.startsWith('http://') || s.startsWith('https://')) return s;
    if (s.startsWith('//')) return 'https:' + s;
    if (s.startsWith('/api/')) return s;
    if (s.startsWith('/')) return 'https://phim.maniakov.bond' + s;
    return resolveImg(s) || IMG_FALLBACK_SVG;
  }

  function formatUpcomingDate(rawDate) {
    const s = String(rawDate || '').trim();
    if (/^\d{4}-\d{2}-\d{2}$/.test(s)) {
      const [y, m, d] = s.split('-');
      return `${d}/${m}/${y}`;
    }
    if (/^\d{4}-\d{2}$/.test(s)) {
      const [y, m] = s.split('-');
      return `Tháng ${Number(m)}/${y}`;
    }
    return s || tr('Chưa ấn định', 'TBA');
  }

  function getUpcomingCategoryLabel(cat) {
    if (cat === 'anime') return 'Anime';
    if (cat === 'series') return tr('Phim bộ', 'Series');
    return tr('Chiếu rạp', 'Theaters');
  }

  function getUpcomingStatusBadge(item) {
    if (item.lifecycle === 'available' && item.availableSlug) {
      return { text: tr('Đã có • Xem ngay', 'Available • Watch now'), cls: 'is-avail' };
    }
    if (item.lifecycle === 'updating') {
      return { text: tr('Đã ra rạp • Đang cập nhật', 'In theaters • Updating'), cls: 'is-wait' };
    }
    if (item.daysUntil === 0) return { text: tr('Ra mắt hôm nay', 'Out today'), cls: 'is-soon' };
    if (item.daysUntil === 1) return { text: tr('Ra mắt ngày mai', 'Out tomorrow'), cls: 'is-soon' };
    if (typeof item.daysUntil === 'number' && item.daysUntil > 1) {
      return {
        text: tr(`Còn ${item.daysUntil} ngày`, `In ${item.daysUntil} days`),
        cls: item.daysUntil <= 14 ? 'is-soon' : 'is-up'
      };
    }
    return { text: tr('Sắp ra mắt', 'Coming soon'), cls: 'is-up' };
  }

  function isUpcomingReminded(id) {
    return (state.upcoming.reminders || []).some(r => r && r.id === id);
  }

  function saveUpcomingReminders() {
    try { localStorage.setItem('mf_upcoming_reminders_v1', JSON.stringify(state.upcoming.reminders || [])); } catch {}
    if (state.token) {
      api('/api/user/settings', {
        method: 'POST',
        json: { upcomingReminders: state.upcoming.reminders || [] },
        timeoutMs: 10000
      }).catch(() => {});
    }
  }

  function saveUpcomingNotifLog() {
    try { localStorage.setItem('mf_upcoming_notif_log_v1', JSON.stringify(state.upcoming.notifLog || [])); } catch {}
  }

  function updateUpcomingBellBadge() {
    const badge = document.getElementById('upcomingBellBadge');
    if (!badge) return;
    const unread = (state.upcoming.notifLog || []).filter(n => n && !n.read).length;
    badge.textContent = unread > 9 ? '9+' : String(unread);
    badge.classList.toggle('hidden', unread <= 0);
  }

  async function requestDesktopNotifPermission() {
    if (typeof Notification === 'undefined') return 'unsupported';
    if (Notification.permission === 'default') {
      try { return await Notification.requestPermission(); } catch { return 'default'; }
    }
    return Notification.permission;
  }

  function sendDesktopWebNotification(title, body, iconUrl, availSlug) {
    if (typeof Notification === 'undefined' || Notification.permission !== 'granted') return;
    try {
      const n = new Notification(title, {
        body,
        icon: iconUrl || undefined,
        tag: `mf-up-${availSlug || title}`
      });
      n.onclick = () => {
        try { window.focus(); } catch {}
        if (availSlug) openDetail(availSlug);
        else switchTab('upcoming');
      };
    } catch {}
  }

  function findUpcomingItemById(id) {
    if (!id) return null;
    const d = state.upcoming.data || {};
    const pools = [...(d.upcoming || []), ...(d.updating || []), ...(d.available || [])];
    const hit = pools.find(x => x && x.id === id);
    if (hit) return hit;
    const rem = (state.upcoming.reminders || []).find(r => r && r.id === id);
    if (!rem) return null;
    return {
      id: rem.id,
      title: rem.title,
      poster: rem.poster,
      releaseDate: rem.releaseDate,
      category: rem.category || 'movie',
      lifecycle: rem._live?.lifecycle || 'upcoming',
      availableSlug: rem._live?.availableSlug || '',
      daysUntil: rem._live?.daysUntil ?? null
    };
  }

  async function toggleUpcomingReminder(item) {
    if (!item || !item.id) return;
    const exists = isUpcomingReminded(item.id);
    if (exists) {
      state.upcoming.reminders = (state.upcoming.reminders || []).filter(r => r.id !== item.id);
      saveUpcomingReminders();
      toast(tr(`Đã hủy nhắc lịch: ${item.title}`, `Removed reminder: ${item.title}`));
    } else {
      state.upcoming.reminders = [
        {
          id: item.id,
          title: item.title || item.originTitle || 'Phim sắp chiếu',
          poster: item.poster || '',
          releaseDate: item.releaseDate || '',
          category: item.category || 'movie',
          addedAt: Date.now()
        },
        ...(state.upcoming.reminders || []).filter(r => r.id !== item.id)
      ].slice(0, 100);
      saveUpcomingReminders();
      const perm = await requestDesktopNotifPermission();
      const extra = perm === 'granted'
        ? tr(' • Sẽ gửi thông báo ngay khi có nguồn xem!', ' • Desktop alerts enabled!')
        : tr(' • Bấm chuông góc trên để xem thông báo.', ' • Check the bell icon for alerts.');
      toast(tr(`Đã đặt nhắc "${item.title}"${extra}`, `Reminder set for "${item.title}"`));
    }
    document.querySelectorAll('[data-up-remind]').forEach(btn => {
      const id = btn.getAttribute('data-up-remind');
      const active = isUpcomingReminded(id);
      btn.classList.toggle('is-reminded', active);
      btn.title = active ? tr('Đã đặt nhắc — bấm để hủy', 'Reminded — click to cancel') : tr('Nhắc tôi khi có phim', 'Remind me');
      btn.innerHTML = svgIcon(active ? 'bellFill' : 'bell', 13);
    });
    const modalBtn = document.getElementById('btnUpModalRemind');
    if (modalBtn && state.upcoming.modalItem?.id === item.id) {
      const active = isUpcomingReminded(item.id);
      modalBtn.className = active ? 'btn-accent' : 'btn-glass';
      modalBtn.innerHTML = `${svgIcon(active ? 'bellFill' : 'bell', 14)}<span>${active ? tr('Đang nhắc lịch (Bấm để hủy)', 'Reminded (Click to cancel)') : tr('Nhắc tôi khi có phim', 'Remind me')}</span>`;
    }
    if (state.tab === 'upcoming' && state.upcoming.subTab === 'reminders') {
      render();
    }
    updateUpcomingBellBadge();
  }

  async function checkUpcomingReminders() {
    const reminders = state.upcoming.reminders || [];
    if (!reminders.length) {
      updateUpcomingBellBadge();
      return;
    }
    try {
      const json = await api('/api/upcoming/check-reminders', {
        method: 'POST',
        json: { items: reminders },
        timeoutMs: 12000
      });
      const statuses = json?.statuses || {};
      let added = 0;

      for (const rem of reminders) {
        const st = statuses[rem.id];
        if (!st) continue;
        rem._live = st;
        if (st.lifecycle === 'available' && st.availableSlug) {
          const key = `avail:${rem.id}:${st.availableSlug}`;
          if (!state.upcoming.notifLog.some(n => n.key === key)) {
            state.upcoming.notifLog.unshift({
              key,
              id: rem.id,
              title: st.title || rem.title,
              poster: st.poster || rem.poster,
              slug: st.availableSlug,
              kind: 'available',
              msg: tr('Phim bạn đặt nhắc đã có bản xem trên ManiFlix!', 'Your reminded movie is now available!'),
              ts: Date.now(),
              read: false
            });
            added++;
            sendDesktopWebNotification(
              tr(`${st.title || rem.title} đã có trên ManiFlix!`, `${st.title || rem.title} is now streaming!`),
              tr('Bấm để mở xem phim ngay.', 'Click to watch now.'),
              resolveUpcomingImg(st.poster || rem.poster),
              st.availableSlug
            );
          }
        } else if (st.daysUntil === 0) {
          const key = `today:${rem.id}:${json.today || ''}`;
          if (!state.upcoming.notifLog.some(n => n.key === key)) {
            state.upcoming.notifLog.unshift({
              key,
              id: rem.id,
              title: st.title || rem.title,
              poster: st.poster || rem.poster,
              slug: '',
              kind: 'today',
              msg: tr('Hôm nay là ngày ra mắt — nguồn xem đang được cập nhật.', 'Premieres today — stream source is updating.'),
              ts: Date.now(),
              read: false
            });
            added++;
            sendDesktopWebNotification(
              tr(`Hôm nay ra mắt: ${st.title || rem.title}`, `Releasing today: ${st.title || rem.title}`),
              tr('Phim bạn quan tâm khởi chiếu hôm nay. ManiFlix sẽ báo ngay khi có nguồn.', 'Premieres today. ManiFlix will alert you when ready.'),
              resolveUpcomingImg(st.poster || rem.poster),
              ''
            );
          }
        }
      }

      if (added > 0) {
        state.upcoming.notifLog = state.upcoming.notifLog.slice(0, 40);
        saveUpcomingNotifLog();
        toast(tr('Có thông báo mới về phim bạn đã đặt nhắc!', 'New alert for a movie on your reminder list!'));
      }
      updateUpcomingBellBadge();
    } catch {}
  }

  function closeUpcomingNotifPopover() {
    state.upcoming.notifPopoverOpen = false;
    const pop = document.getElementById('mfUpcomingNotifPopover');
    if (pop) pop.remove();
  }

  function renderUpcomingNotifPopover() {
    let pop = document.getElementById('mfUpcomingNotifPopover');
    if (!pop) {
      pop = document.createElement('div');
      pop.id = 'mfUpcomingNotifPopover';
      pop.className = 'up-notif-popover';
      pop.onclick = (e) => e.stopPropagation();
      document.body.appendChild(pop);
    }

    const perm = typeof Notification !== 'undefined' ? Notification.permission : 'unsupported';
    let permHtml = '';
    if (perm === 'default') {
      permHtml = `<button type="button" id="btnUpReqNotifPerm" class="chip active" style="padding:5px 10px;font-size:11px">${tr('Bật thông báo desktop', 'Enable alerts')}</button>`;
    } else if (perm === 'granted') {
      permHtml = `<span style="font-size:11px;color:#34d399;font-weight:700">${tr('Thông báo desktop đang bật', 'Desktop alerts active')}</span>`;
    } else {
      permHtml = `<span style="font-size:11px;color:var(--text-secondary)">${tr('Thông báo trong ứng dụng', 'In-app alerts active')}</span>`;
    }

    const log = state.upcoming.notifLog || [];
    const itemsHtml = log.length
      ? log.map(n => `
          <div class="up-notif-item ${n.read ? '' : 'unread'}" data-up-notif-key="${esc(n.key)}" data-up-notif-slug="${esc(n.slug || '')}">
            <img src="${esc(resolveUpcomingImg(n.poster))}" alt="" style="width:40px;height:58px;object-fit:cover;border-radius:8px;flex-shrink:0" />
            <div style="min-width:0;flex:1">
              <div style="font-size:12.5px;font-weight:800;color:var(--text-primary);white-space:nowrap;overflow:hidden;text-overflow:ellipsis">${esc(n.title)}</div>
              <div style="font-size:11.5px;color:var(--text-secondary);margin-top:2px;line-height:1.35">${esc(n.msg)}</div>
            </div>
          </div>`).join('')
      : `<div style="padding:20px 12px;text-align:center;color:var(--text-secondary);font-size:12px">
           ${tr('Chưa có thông báo mới. Bấm biểu tượng chuông ở phim sắp tới để nhận báo khi có bản xem!', 'No alerts yet. Tap the bell on any upcoming release to get notified!')}
         </div>`;

    pop.innerHTML = `
      <div class="up-notif-head">
        <span>${tr('Thông báo Phim Sắp Tới', 'Upcoming Alerts')}</span>
        <button type="button" id="btnUpMarkAllRead" style="font-size:11px;color:var(--accent);background:none;border:none;cursor:pointer;font-weight:700">${tr('Đánh dấu đã đọc', 'Mark all read')}</button>
      </div>
      <div class="up-notif-body">${itemsHtml}</div>
      <div class="up-notif-foot">
        ${permHtml}
        <button type="button" id="btnUpGoSchedule" style="font-size:11.5px;font-weight:700;color:var(--text-secondary);background:none;border:none;cursor:pointer">${tr('Xem Lịch chiếu →', 'View Schedule →')}</button>
      </div>
    `;

    pop.querySelectorAll('[data-up-notif-key]').forEach(el => {
      el.onclick = () => {
        const key = el.getAttribute('data-up-notif-key');
        const slug = el.getAttribute('data-up-notif-slug');
        state.upcoming.notifLog.forEach(x => { if (x.key === key) x.read = true; });
        saveUpcomingNotifLog();
        updateUpcomingBellBadge();
        closeUpcomingNotifPopover();
        if (slug) openDetail(slug);
        else switchTab('upcoming');
      };
    });
    const markBtn = document.getElementById('btnUpMarkAllRead');
    if (markBtn) markBtn.onclick = () => {
      state.upcoming.notifLog.forEach(x => { x.read = true; });
      saveUpcomingNotifLog();
      updateUpcomingBellBadge();
      renderUpcomingNotifPopover();
    };
    const reqBtn = document.getElementById('btnUpReqNotifPerm');
    if (reqBtn) reqBtn.onclick = async () => {
      await requestDesktopNotifPermission();
      renderUpcomingNotifPopover();
    };
    const goBtn = document.getElementById('btnUpGoSchedule');
    if (goBtn) goBtn.onclick = () => {
      closeUpcomingNotifPopover();
      switchTab('upcoming');
    };
  }

  function toggleUpcomingNotifPopover() {
    if (state.upcoming.notifPopoverOpen) closeUpcomingNotifPopover();
    else {
      state.upcoming.notifPopoverOpen = true;
      renderUpcomingNotifPopover();
    }
  }

  async function loadUpcomingData() {
    if (state.upcoming.loading) return;
    state.upcoming.loading = true;
    state.upcoming.error = '';
    try {
      const json = await api('/api/upcoming', { cache: 'no-store', timeoutMs: 18000 });
      if (json && json.ok !== false) {
        state.upcoming.data = {
          upcoming: Array.isArray(json.upcoming) ? json.upcoming : [],
          updating: Array.isArray(json.updating) ? json.updating : [],
          available: Array.isArray(json.available) ? json.available : [],
          counts: json.counts || { upcoming: 0, updating: 0, available: 0 }
        };
        state.upcoming.loaded = true;
        checkUpcomingReminders();
      }
    } catch (e) {
      state.upcoming.error = e?.message || tr('Không thể tải lịch phim sắp chiếu.', 'Failed to load upcoming schedule.');
    } finally {
      state.upcoming.loading = false;
      if (!state.detailSlug && (state.tab === 'discover' || state.tab === 'upcoming')) {
        render();
      }
    }
  }

  function renderUpcomingCardHtml(item) {
    const st = getUpcomingStatusBadge(item);
    const rem = isUpcomingReminded(item.id);
    const dateStr = formatUpcomingDate(item.releaseDate);
    const poster = resolveUpcomingImg(item.poster);
    const title = item.title || item.originTitle || 'Chưa rõ tên';
    const sub = item.originTitle || dateStr;
    return `
      <div class="up-card" data-up-id="${esc(item.id)}">
        <div class="up-poster-wrap">
          <img loading="lazy" decoding="async" src="${esc(poster)}" alt="${esc(title)}" />
          <div class="up-grad"></div>
          <div class="up-top-badges">
            <span class="up-pill ${st.cls}">${esc(st.text)}</span>
            <span class="up-cat-pill">${esc(getUpcomingCategoryLabel(item.category))}</span>
          </div>
          <button type="button" class="up-bell-btn ${rem ? 'is-reminded' : ''}" data-up-remind="${esc(item.id)}" title="${esc(rem ? tr('Đã đặt nhắc — bấm để hủy', 'Reminded — click to cancel') : tr('Nhắc tôi khi có phim', 'Remind me'))}" aria-label="Nhắc tôi">
            ${svgIcon(rem ? 'bellFill' : 'bell', 13)}
          </button>
          <div class="up-date-foot">
            <span class="up-date-tag">${svgIcon('calendar', 11)}<span>${esc(dateStr)}</span></span>
          </div>
        </div>
        <div class="movie-name" title="${esc(title)}">${esc(title)}</div>
        <div class="movie-meta" title="${esc(sub)}">${esc(sub)}</div>
      </div>`;
  }

  function renderUpcomingHomeSection() {
    const rawList = state.upcoming.data?.upcoming || [];
    if (!rawList.length) return '';
    const filter = state.upcoming.homeTypeFilter || 'all';
    const list = filter === 'all' ? rawList : rawList.filter(x => x.category === filter);
    const totalCount = state.upcoming.data?.counts?.upcoming ?? rawList.length;
    const types = [
      { id: 'all', label: tr('Tất cả', 'All') },
      { id: 'movie', label: tr('Chiếu rạp', 'Theaters') },
      { id: 'anime', label: 'Anime' },
      { id: 'series', label: tr('Phim bộ', 'Series') }
    ];

    return `
      <section id="upcomingHomeSection">
        <div class="up-section-head">
          <div>
            <div class="up-eyebrow">${tr('LỊCH CHIẾU', 'COMING SOON')}</div>
            <h3 class="up-title-row">
              <span class="up-bar"></span>
              <span>${tr('Phim Sắp Tới', 'Upcoming Releases')}</span>
            </h3>
          </div>
          <div class="up-controls">
            ${types.map(tp => `<button type="button" class="chip ${filter === tp.id ? 'active' : ''}" data-up-home-type="${tp.id}">${esc(tp.label)}</button>`).join('')}
            <button type="button" id="btnUpHomeSeeAll" class="tb-btn" style="padding:6px 12px;border-radius:10px;border-color:color-mix(in srgb, var(--accent) 45%, transparent)">
              <span>${tr(`Xem tất cả (${totalCount})`, `View all (${totalCount})`)}</span>
              ${svgIcon('forward', 13)}
            </button>
            <div class="rail-nav-group">
              <button type="button" class="rail-nav-btn" data-rail-target="railUpcoming" data-rail-dir="-1" title="Cuộn trái">${svgIcon('chevLeft', 14)}</button>
              <button type="button" class="rail-nav-btn" data-rail-target="railUpcoming" data-rail-dir="1" title="Cuộn phải">${svgIcon('chevRight', 14)}</button>
            </div>
          </div>
        </div>
        ${list.length
          ? `<div class="rail" id="railUpcoming">${list.slice(0, 20).map(renderUpcomingCardHtml).join('')}</div>`
          : `<div class="glass-box" style="text-align:center;color:var(--text-secondary)">${tr('Chưa có phim sắp chiếu thuộc mục này.', 'No upcoming releases in this category yet.')}</div>`}
      </section>`;
  }

  function renderUpcomingView() {
    const d = state.upcoming.data || {};
    const allMap = new Map();
    for (const it of [...(d.upcoming || []), ...(d.updating || []), ...(d.available || [])]) {
      if (it && it.id) allMap.set(it.id, it);
    }
    const remList = (state.upcoming.reminders || []).map(r => {
      const live = allMap.get(r.id);
      if (live) return live;
      return {
        id: r.id,
        title: r.title,
        poster: r.poster,
        releaseDate: r.releaseDate,
        category: r.category || 'movie',
        lifecycle: r._live?.lifecycle || 'upcoming',
        availableSlug: r._live?.availableSlug || '',
        daysUntil: r._live?.daysUntil ?? null
      };
    });

    const tab = state.upcoming.subTab || 'upcoming';
    const tabItems = tab === 'updating'
      ? (d.updating || [])
      : (tab === 'available'
          ? (d.available || [])
          : (tab === 'reminders' ? remList : (d.upcoming || [])));

    const typeFilter = state.upcoming.typeFilter || 'all';
    const filtered = typeFilter === 'all' ? [...tabItems] : tabItems.filter(x => x.category === typeFilter);
    if (state.upcoming.sort === 'date' && tab === 'upcoming') {
      filtered.sort((a, b) => {
        const da = typeof a.daysUntil === 'number' ? a.daysUntil : 999999;
        const db = typeof b.daysUntil === 'number' ? b.daysUntil : 999999;
        return da - db || (b.hypeScore || 0) - (a.hypeScore || 0);
      });
    }

    const subTabs = [
      { id: 'upcoming', label: tr('Sắp chiếu', 'Coming Soon'), cnt: (d.upcoming || []).length },
      { id: 'updating', label: tr('Chờ cập nhật', 'Pending Source'), cnt: (d.updating || []).length },
      { id: 'available', label: tr('Vừa có bản xem', 'Now Streaming'), cnt: (d.available || []).length },
      { id: 'reminders', label: tr('Đã đặt nhắc', 'Reminders'), cnt: remList.length }
    ];
    const types = [
      { id: 'all', label: tr('Tất cả', 'All') },
      { id: 'movie', label: tr('Chiếu rạp', 'Theaters') },
      { id: 'anime', label: 'Anime' },
      { id: 'series', label: tr('Phim bộ', 'Series') }
    ];

    let bodyHtml = '';
    if (state.upcoming.loading && !state.upcoming.loaded) {
      bodyHtml = `<div class="glass-box" style="text-align:center;color:var(--text-secondary)">${tr('Đang tải lịch phim sắp chiếu...', 'Loading upcoming schedule...')}</div>`;
    } else if (state.upcoming.error && !state.upcoming.loaded) {
      bodyHtml = `<div class="glass-box" style="display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap">
        <span>${esc(state.upcoming.error)}</span>
        <button type="button" class="btn-accent" id="btnUpcomingRetry">${tr('Thử lại', 'Retry')}</button>
      </div>`;
    } else if (!filtered.length) {
      const emptyMsg = tab === 'reminders'
        ? tr('Bạn chưa đặt nhắc phim nào. Bấm biểu tượng chuông trên bất kỳ phim sắp tới nào để nhận thông báo!', 'No reminders yet. Click the bell icon on any upcoming title to get notified!')
        : tr('Chưa có phim phù hợp trong mục này.', 'No titles match this filter yet.');
      bodyHtml = `<div class="glass-box" style="text-align:center;color:var(--text-secondary);padding:34px 16px">${esc(emptyMsg)}</div>`;
    } else {
      bodyHtml = `<div class="movie-grid" id="upcomingFullGrid">${filtered.map(renderUpcomingCardHtml).join('')}</div>`;
    }

    return `
      <div class="up-section-head" style="margin-top:4px">
        <div>
          <div class="up-eyebrow">${tr('LỊCH CHIẾU', 'RELEASE SCHEDULE')}</div>
          <h2 class="up-title-row" style="font-size:22px">
            <span class="up-bar" style="height:22px"></span>
            <span>${tr('Lịch Phim Sắp Tới', 'Upcoming Movies & Series')}</span>
          </h2>
          <div class="up-sub">${esc(tr('Những bộ phim sắp ra rạp và chuẩn bị lên sóng.', "What's hitting theaters and coming soon."))}</div>
        </div>
        <div class="up-controls">
          <button type="button" class="chip ${state.upcoming.sort === 'hype' ? 'active' : ''}" data-up-sort="hype">${tr('Đáng chú ý', 'Popular')}</button>
          <button type="button" class="chip ${state.upcoming.sort === 'date' ? 'active' : ''}" data-up-sort="date">${tr('Ra mắt sớm nhất', 'Soonest')}</button>
        </div>
      </div>
      <div class="up-subtabs">
        ${subTabs.map(st => `
          <button type="button" class="up-subtab ${tab === st.id ? 'active' : ''}" data-up-subtab="${st.id}">
            <span>${esc(st.label)}</span>
            <span class="cnt">${st.cnt}</span>
          </button>`).join('')}
      </div>
      <div class="chips-row">
        ${types.map(tp => `<button type="button" class="chip ${typeFilter === tp.id ? 'active' : ''}" data-up-full-type="${tp.id}">${esc(tp.label)}</button>`).join('')}
      </div>
      ${bodyHtml}
    `;
  }

  function upcomingTrailerKeys(detail) {
    const keys = Array.isArray(detail?.trailerKeys) ? detail.trailerKeys : [];
    // A checked empty list supersedes stale links on cards and saved reminders.
    if (detail?.trailerChecked === true && !keys.length) return [];
    const ids = keys.length ? keys : [detail?.trailerKey];
    return [...new Set(ids.filter(k => typeof k === 'string' && /^[\w-]{11}$/.test(k)))].slice(0, 4);
  }

  function attachUpcomingTrailer(root, detail) {
    const box = root.querySelector('.up-trailer-box');
    const status = root.querySelector('#upTrailerStatus');
    const button = root.querySelector('#btnUpModalYt');
    const label = button.querySelector('span');
    const search = root.querySelector('#btnUpModalYtFallback');
    const keys = upcomingTrailerKeys(detail);
    const host = 'https://www.youtube-nocookie.com';
    let disposePlayer = () => {};

    function offerLink(key) {
      label.textContent = key ? tr('Mở trailer trên YouTube', 'Open trailer on YouTube') : search.textContent;
      button.onclick = key ? () => openExternalUrl('https://www.youtube.com/watch?v=' + key) : search.onclick;
    }

    function fallback(externalKey = '') {
      box.hidden = true;
      status.textContent = externalKey
        ? tr('Không thể phát trailer trong ứng dụng.', 'Unable to play the trailer in this app.')
        : tr('Chưa có trailer khả dụng.', 'No trailer available.');
      offerLink(externalKey);
      search.classList.toggle('hidden', !externalKey);
    }

    if (!keys.length) return fallback();
    // The native Linux scheme cannot provide an HTTP origin to YouTube.
    if (!/^https?:\/\//.test(location.origin)) {
      return fallback(keys[0]);
    }

    function next() {
      const key = keys.shift();
      if (!key) return fallback();
      offerLink(key);
      box.hidden = false;
      const frame = document.createElement('iframe');
      frame.title = 'Trailer';
      frame.referrerPolicy = 'strict-origin-when-cross-origin';
      frame.allow = 'autoplay; encrypted-media; gyroscope; picture-in-picture';
      frame.allowFullscreen = true;
      frame.src = host + '/embed/' + key + '?enablejsapi=1&rel=0&origin=' + encodeURIComponent(location.origin);

      // Keep remote scripts inside the player frame, outside the native app context.
      const post = message => frame.contentWindow?.postMessage(JSON.stringify({ id: 1, channel: 'widget', ...message }), host);
      function listen() {
        post({ event: 'listening' });
        post({ event: 'command', func: 'addEventListener', args: ['onError'] });
      }
      function failed(code) {
        if (!frame.isConnected) return;
        disposePlayer();
        // Deleted videos can also report 'embedding disabled' (150).
        // Keep a direct watch link only for client/connection failures.
        if (code === 153 || code === 'connection') fallback(key);
        else next();
      }
      function receive(event) {
        if (event.origin !== host || event.source !== frame.contentWindow || !frame.isConnected) return;
        let msg;
        try { msg = JSON.parse(event.data); } catch { return; }
        if (msg?.event === 'onError') failed(Number(msg.info));
        if (msg?.event === 'onReady') {
          clearTimeout(timeout);
          clearInterval(handshake);
          frame.onload = null;
          status.textContent = 'Trailer';
        }
      }
      const timeout = setTimeout(() => failed('connection'), 8000);
      const handshake = setInterval(listen, 350);
      window.addEventListener('message', receive);
      frame.onload = listen;
      frame.onerror = () => failed('connection');
      box.appendChild(frame);
      disposePlayer = () => {
        clearTimeout(timeout);
        clearInterval(handshake);
        window.removeEventListener('message', receive);
        frame.onload = frame.onerror = null;
        frame.remove();
      };
    }
    // Escape, gamepad back, and other modals can all replace the root directly.
    const observer = new MutationObserver(() => {
      if (box.isConnected) return;
      observer.disconnect();
      disposePlayer();
    });
    observer.observe(root, { childList: true });
    next();
  }

  async function openUpcomingDetailModal(item) {
    if (!item || !item.id) return;
    const root = document.getElementById('modalRoot');
    if (!root) return;
    state.upcoming.modalItem = Object.assign({}, item);

    const closeModal = () => {
      state.upcoming.modalItem = null;
      root.innerHTML = '';
      restoreGamepadFocusIfActive();
    };

    const drawModal = (it) => {
      const st = getUpcomingStatusBadge(it);
      const dateStr = formatUpcomingDate(it.releaseDate);
      const poster = resolveUpcomingImg(it.poster);
      const backdrop = resolveUpcomingImg(it.backdrop || it.poster);
      const activeRem = isUpcomingReminded(it.id);
      const noticeHtml = (it.lifecycle === 'available' && it.availableSlug)
        ? `<div style="margin-top:10px;padding:10px 12px;border-radius:10px;background:rgba(16,185,129,0.14);border:1px solid rgba(16,185,129,0.4);color:#a7f3d0;font-size:12.5px;font-weight:700">${tr('Kho phim ManiFlix đã có bản xem đầy đủ — bấm nút bên dưới để xem ngay!', 'Now streaming on ManiFlix — click below to watch now!')}</div>`
        : (it.lifecycle === 'updating'
            ? `<div style="margin-top:10px;padding:10px 12px;border-radius:10px;background:rgba(217,119,6,0.15);border:1px solid rgba(217,119,6,0.4);color:#fde68a;font-size:12.5px">${tr(`Phim đã tới ngày công chiếu (${dateStr}). ManiFlix đang cập nhật nguồn xem và sẽ báo ngay khi có!`, `This title passed its release date (${dateStr}). We will notify you as soon as a stream is available.`)}</div>`
            : '');

      root.innerHTML = `
        <div class="modal-backdrop" id="upDetailBackdrop">
          <div class="up-modal-card" role="dialog" aria-modal="true">
            <button type="button" id="btnUpModalClose" class="p-btn p-btn-icon" style="position:absolute;top:12px;right:12px;z-index:20;border-radius:999px;background:rgba(12,12,18,0.82)" title="Đóng (Esc)">${svgIcon('close', 14)}</button>
            <div class="up-modal-hero">
              <img class="up-modal-bg" src="${esc(backdrop)}" alt="" />
              <img class="up-modal-poster" src="${esc(poster)}" alt="${esc(it.title || '')}" />
              <div class="up-modal-meta">
                <div style="display:flex;gap:6px;flex-wrap:wrap;margin-bottom:8px">
                  <span class="up-pill ${st.cls}">${esc(st.text)}</span>
                  <span class="up-cat-pill">${esc(getUpcomingCategoryLabel(it.category))}</span>
                  <span class="up-cat-pill">${esc(dateStr)}</span>
                </div>
                <h3 style="font-size:20px;font-weight:800;color:#fff;margin:0;line-height:1.25">${esc(it.title || '')}</h3>
                ${it.originTitle ? `<div style="font-size:13px;color:#cbd5e1;margin-top:3px">${esc(it.originTitle)}</div>` : ''}
                ${Array.isArray(it.genres) && it.genres.length ? `<div style="font-size:12px;color:#94a3b8;margin-top:6px">${it.genres.map(esc).join(' · ')}</div>` : ''}
              </div>
            </div>
            <div style="padding:0 20px 20px">
              ${noticeHtml}
              <p style="font-size:13px;line-height:1.58;color:var(--text-secondary);margin:14px 0 16px">${esc(it.overview || tr('Thông tin nội dung chi tiết đang được cập nhật.', 'Synopsis is being updated.'))}</p>
              <div style="display:flex;gap:10px;flex-wrap:wrap;margin-bottom:16px">
                ${(it.lifecycle === 'available' && it.availableSlug)
                  ? `<button type="button" id="btnUpModalWatchNow" class="btn-accent">${svgIcon('play', 14)}<span>${tr('Xem phim ngay', 'Watch now')}</span></button>`
                  : `<button type="button" id="btnUpModalRemind" class="${activeRem ? 'btn-accent' : 'btn-glass'}" style="${activeRem ? '' : 'color:var(--text-primary)'}">${svgIcon(activeRem ? 'bellFill' : 'bell', 14)}<span>${activeRem ? tr('Đang nhắc lịch (Bấm để hủy)', 'Reminded (Click to cancel)') : tr('Nhắc tôi khi có phim', 'Remind me')}</span></button>`}
                <button type="button" id="btnUpModalYt" class="btn-glass" style="color:var(--text-primary)">
                  ${svgIcon('youtube', 15)}
                  <span>${tr('Tìm trailer trên YouTube', 'Search YouTube for a trailer')}</span>
                </button>
              </div>
              <div id="upTrailerStatus" role="status" style="font-size:12px;font-weight:700;color:var(--text-secondary);margin-bottom:8px">${tr('Đang kiểm tra trailer…', 'Checking trailer availability…')}</div>
              <button type="button" id="btnUpModalYtFallback" class="tb-btn hidden">${tr('Tìm trailer trên YouTube', 'Search YouTube for a trailer')}</button>
              <div class="up-trailer-box" hidden></div>
            </div>
          </div>
        </div>
      `;

      document.getElementById('upDetailBackdrop').onclick = (e) => {
        if (e.target && e.target.id === 'upDetailBackdrop') closeModal();
      };
      document.getElementById('btnUpModalClose').onclick = closeModal;

      const watchBtn = document.getElementById('btnUpModalWatchNow');
      if (watchBtn && it.availableSlug) {
        watchBtn.onclick = () => {
          const targetSlug = it.availableSlug;
          closeModal();
          openDetail(targetSlug);
        };
      }
      const remBtn = document.getElementById('btnUpModalRemind');
      if (remBtn) {
        remBtn.onclick = () => toggleUpcomingReminder(state.upcoming.modalItem || it);
      }
      const query = (it.originTitle || it.title || '') + ' official trailer';
      const searchUrl = 'https://www.youtube.com/results?search_query=' + encodeURIComponent(query).replace(/[!'()*]/g, c => '%' + c.charCodeAt(0).toString(16));
      const search = () => openExternalUrl(searchUrl);
      document.getElementById('btnUpModalYt').onclick = search;
      document.getElementById('btnUpModalYtFallback').onclick = search;
    };

    drawModal(state.upcoming.modalItem);
    const backdrop = document.getElementById('upDetailBackdrop');
    let detail;
    try {
      const json = await api(`/api/upcoming/detail?id=${encodeURIComponent(item.id)}`, { timeoutMs: 14000 });
      if (json?.item?.id === item.id) detail = json.item;
    } catch {}
    if (!backdrop.isConnected) return;
    if (detail) {
      state.upcoming.modalItem = detail;
      if (detail.overview && !item.overview) drawModal(detail);
    }
    attachUpcomingTrailer(root, detail);
  }

  async function loadMovieCommunity(slug) {
    if (!slug) return;
    try {
      const data = await api(`/api/movie/${encodeURIComponent(slug)}/community`, { cache: 'no-store', timeoutMs: 12000 });
      if (state.detailSlug === slug) {
        state.detailCommunity = {
          likes: Number(data?.likes) || 0,
          userLiked: Boolean(data?.userLiked),
          comments: Array.isArray(data?.comments) ? data.comments : []
        };
        const activeId = document.activeElement && document.activeElement.id;
        if (activeId !== 'commentTextInput' && activeId !== 'commentAuthorInput') {
          render();
        }
      }
    } catch {}
  }

  async function loadRelatedFilms(slug, genre) {
    const routes = [`/api/recommendations?context=${encodeURIComponent(slug)}&limit=20`];
    if (genre) routes.push(`/api/the-loai?slug=${encodeURIComponent(genre)}&page=1`);
    for (const url of routes) {
      const response = await api(url, {timeoutMs: 10000}).catch(() => null);
      if (state.detailSlug !== slug) return [];
      if (!Array.isArray(response?.items)) continue;
      const seen = new Set();
      const picks = response.items.filter(m => {
        if (!m?.slug || m.slug === slug || isBlocked(m.slug) || seen.has(m.slug)) return false;
        const title = (m.origin_name || m.name || '').trim().toLowerCase();
        const key = m.type === 'single' && title && m.year ? `work:${title}|${m.year}` : null;
        if (key && seen.has(key)) return false;
        seen.add(m.slug);
        if (key) seen.add(key);
        return true;
      });
      if (picks.length) return picks.slice(0, 10);
    }
    return [];
  }

  async function openDetail(slug) {
    state.detailSlug = slug;
    state.detailLoading = true;
    state.detailError = '';
    state.detailData = null;
    state.detailFranchise = [];
    state.detailRelated = [];
    state.detailCommunity = { likes: 0, userLiked: false, comments: [] };
    state.detailCommentText = '';
    state.detailCommentAuthor = '';
    state.detailCommunityBusy = false;
    state.selectedServerIdx = 0;
    state.epFilter = '';
    render();
    try {
      const res = await fetchMovieDetailCached(slug);
      if (state.detailSlug !== slug) return;
      if (!res || !res.movie) {
        throw new Error(tr('Không tìm thấy thông tin phim.', 'Movie details unavailable.'));
      }
      state.detailData = res;
      state.detailLoading = false;
      state.detailError = '';
      setAmbientUrl(resolveImg(res.movie.poster_url || res.movie.thumb_url));
      render();

      // Secondary calls run non-blocking after movie info & episodes have rendered
      api(`/api/franchise?slug=${encodeURIComponent(slug)}`, { timeoutMs: 14000 })
        .then(fr => {
          if (state.detailSlug !== slug || !fr) return;
          state.detailFranchise = sortFranchiseList(fr.seasons || []);
          state.detailFranchiseMeta = {
            baseTitle: cleanFranchiseTitle(fr.baseTitle || ''),
            baseTitleVi: cleanFranchiseTitle(fr.baseTitleVi || res.movie?.vi_name || ''),
            baseTitleEn: cleanFranchiseTitle(fr.baseTitleEn || res.movie?.en_name || ''),
            baseTitleRomaji: cleanFranchiseTitle(fr.baseTitleRomaji || res.movie?.romaji_name || '')
          };
          const activeId = document.activeElement && document.activeElement.id;
          if (activeId !== 'commentTextInput' && activeId !== 'commentAuthorInput' && activeId !== 'epSearchInput') {
            render();
          }
        })
        .catch(() => {});

      loadMovieCommunity(slug);

      loadRelatedFilms(slug, res.movie?.category?.[0]?.slug)
        .then(items => {
          if (state.detailSlug !== slug || !items.length) return;
          state.detailRelated = items;
          const activeId = document.activeElement?.id;
          if (!['commentTextInput','commentAuthorInput','epSearchInput'].includes(activeId)) render();
        })
        .catch(() => {});
    } catch (e) {
      if (state.detailSlug !== slug) return;
      state.detailLoading = false;
      const isTimeout = e && (e.name === 'TimeoutError' || e.name === 'AbortError');
      state.detailError = isTimeout
        ? tr('Quá thời gian tải thông tin phim. Vui lòng thử lại.', 'Loading movie details timed out. Please try again.')
        : (e?.message || tr('Không tải được thông tin phim.', 'Failed to load movie details.'));
      toast(state.detailError);
      render();
    }
  }

  function formatPeopleList(val) {
    if (Array.isArray(val)) return val.map(v => String(v || '').trim()).filter(Boolean).join(', ');
    return String(val || '').trim();
  }

  function buildEpisodeButtonsHtml(slug, list, activeEpIndex) {
    const q = (state.epFilter || '').trim().toLowerCase();
    const filtered = list
      .map((ep, idx) => ({ ep, idx }))
      .filter(({ ep }) => !q || String(ep.name || '').toLowerCase().includes(q));
    if (!filtered.length) {
      return `<div style="grid-column:1/-1;color:var(--text-secondary);font-size:12.5px;padding:6px 0">Không tìm thấy tập phù hợp.</div>`;
    }
    return filtered.map(({ ep, idx }) => {
      const pct = getEpisodeProgressPct(slug, idx);
      const isActive = activeEpIndex === idx;
      const watchedCls = pct >= 85 ? 'watched' : '';
      return `
        <button class="ep-btn ${isActive ? 'active' : ''} ${watchedCls}" data-play-ep="${idx}">
          <span>${esc(ep.name)}</span>
          ${pct > 0 ? `<span class="ep-btn-bar"><span style="width:${pct}%"></span></span>` : ''}
        </button>`;
    }).join('');
  }

  function renderDetail() {
    const res = state.detailData;
    let html = `<button class="detail-back" id="btnDetailBack">${svgIcon('back', 14)}<span>Quay lại</span></button>`;
    if (state.detailError) {
      return html + `
        <div class="glass-box" style="display:flex;flex-direction:column;align-items:center;gap:12px;padding:34px 18px;text-align:center">
          <div style="font-size:14px;font-weight:600;color:var(--text-primary)">${esc(state.detailError)}</div>
          <div style="display:flex;gap:10px;flex-wrap:wrap">
            <button type="button" class="btn-accent" id="btnDetailRetry">${svgIcon('refresh', 14)}<span>${tr('Thử lại', 'Retry')}</span></button>
          </div>
        </div>`;
    }
    if (state.detailLoading || !res || !res.movie) {
      return html + `<div class="glass-box">${tr('Đang tải chi tiết phim...', 'Loading movie details...')}</div>`;
    }
    const m = res.movie;
    const servers = res.episodes || [];
    const srv = servers[state.selectedServerIdx] || { server_data: [] };
    const hist = state.history.find(h => h.slug === m.slug);
    const resumePct = hist && hist.duration > 1 ? Math.min(100, Math.round(((hist.currentTime || 0) / hist.duration) * 100)) : 0;
    const synopsis = (m.content || '').replace(/<[^>]+>/g, '').trim();
    const poster = resolveImg(m.poster_url || m.thumb_url) || IMG_FALLBACK_SVG;
    const posterFb = resolveImg(m.thumb_url || m.poster_url) || '';

    const actors = formatPeopleList(m.actor);
    const directors = formatPeopleList(m.director);
    const countries = Array.isArray(m.country) ? m.country.map(c => c.name).filter(Boolean).join(', ') : '';

    const dt = getDisplayTitles(m);
    const detailSubParts = [];
    if (dt.secondary) detailSubParts.push(dt.secondary);
    if (m.year) detailSubParts.push(String(m.year));
    if (m.lang || (Array.isArray(m.sub_langs) && m.sub_langs.length)) detailSubParts.push(formatSubBadge(m));
    const leftCol = `
      <div>
        <img class="detail-poster" decoding="async" src="${esc(poster)}" data-fallback="${esc(posterFb)}" alt="" />
        <h2 class="detail-title">${esc(dt.primary || m.name)}</h2>
        ${detailSubParts.length ? `<div class="detail-origin">${esc(detailSubParts.join(' / '))}</div>` : ''}
        <div class="detail-actions">
          <button class="btn-accent" id="btnDetailPlay">${svgIcon('play', 14)}<span>${hist ? 'Xem tiếp: ' + esc(hist.episodeName || 'Tập 1') : 'Phát'}</span></button>
          <button class="btn-glass detail-like-btn ${state.detailCommunity.userLiked ? 'active' : ''}" id="btnDetailLike" style="color:var(--text-primary)">${svgIcon('thumbsUp', 14)}<span id="detailLikeCount">${state.detailCommunity.likes || 0}</span></button>
          <button class="btn-glass" id="btnDetailFav" style="color:var(--text-primary)">${svgIcon('bookmark', 14)}<span>${isFavorite(m.slug) ? 'Đã lưu' : 'Lưu'}</span></button>
          <button class="btn-glass" id="btnDetailBlock" style="color:var(--text-primary)">${svgIcon('eyeOff', 14)}<span>Ẩn</span></button>
        </div>
        ${hist ? `
          <div class="glass-box" style="padding:10px 12px">
            <div style="display:flex;justify-content:space-between;font-size:12px">
              <span>Tiến độ: <strong>${esc(hist.episodeName || 'Tập 1')}</strong></span>
              <span style="color:var(--text-secondary)">${formatTime(hist.currentTime || 0)}${hist.duration ? ' / ' + formatTime(hist.duration) : ''} (${resumePct}%)</span>
            </div>
            <div class="progress-track"><div class="progress-fill" style="width:${resumePct}%"></div></div>
          </div>` : ''}
        <div class="chips-row">
          ${m.quality ? `<span class="chip">${esc(m.quality)}</span>` : ''}
          ${m.episode_current ? `<span class="chip">${esc(m.episode_current)}</span>` : ''}
          ${(m.category || []).slice(0, 4).map(c => `<span class="chip">${esc(c.name)}</span>`).join('')}
        </div>
        ${(directors || actors || countries || m.time) ? `
          <div class="glass-box">
            <div style="font-weight:700;margin-bottom:4px">Thông tin phim</div>
            <div class="detail-meta-list">
              ${countries ? `<div class="detail-meta-row"><span class="detail-meta-lbl">Quốc gia</span><span class="detail-meta-val">${esc(countries)}</span></div>` : ''}
              ${m.time ? `<div class="detail-meta-row"><span class="detail-meta-lbl">Thời lượng</span><span class="detail-meta-val">${esc(m.time)}</span></div>` : ''}
              ${directors ? `<div class="detail-meta-row"><span class="detail-meta-lbl">Đạo diễn</span><span class="detail-meta-val">${esc(directors)}</span></div>` : ''}
              ${actors ? `<div class="detail-meta-row"><span class="detail-meta-lbl">Diễn viên</span><span class="detail-meta-val">${esc(actors)}</span></div>` : ''}
            </div>
          </div>` : ''}
        ${synopsis ? `<div class="glass-box"><div style="font-weight:700;margin-bottom:6px">Giới thiệu</div><div style="font-size:13px;line-height:1.5;color:var(--text-secondary)">${esc(synopsis)}</div></div>` : ''}
      </div>`;

    let franchiseHtml = '';
    if (state.detailFranchise.length > 1) {
      const fMeta = state.detailFranchiseMeta || {};
      const fBase = cleanFranchiseTitle(state.prefs.uiLang === 'en'
        ? (fMeta.baseTitleEn || getDisplayTitles({ name: fMeta.baseTitle, vi_name: fMeta.baseTitleVi, en_name: fMeta.baseTitleEn, romaji_name: fMeta.baseTitleRomaji }).primary || '')
        : (fMeta.baseTitleVi || getDisplayTitles({ name: fMeta.baseTitle, vi_name: fMeta.baseTitleVi, en_name: fMeta.baseTitleEn, romaji_name: fMeta.baseTitleRomaji }).primary || ''));
      const fHdr = state.prefs.uiLang === 'en'
        ? (fBase ? `Franchise: ${fBase} (${state.detailFranchise.length} parts)` : `Franchise (${state.detailFranchise.length} parts)`)
        : (fBase ? `Các phần phim: ${fBase} (${state.detailFranchise.length} phần)` : `Các phần phim (${state.detailFranchise.length})`);
      franchiseHtml = `
        <div class="glass-box">
          <div style="display:flex;justify-content:space-between;align-items:center;cursor:pointer" id="btnToggleFranchise">
            <strong>${esc(fHdr)}</strong>
            <span style="display:inline-flex;align-items:center;gap:4px;font-size:12px;color:var(--accent)">${state.franchiseExpanded ? tr('Thu gọn ', 'Collapse ') + svgIcon('chevUp', 13) : tr('Mở rộng ', 'Expand ') + svgIcon('chevDown', 13)}</span>
          </div>
          ${state.franchiseExpanded ? `<div class="franchise-list">${state.detailFranchise.map(s => {
            const fc = formatFranchiseSeasonChip(s, fMeta, state.detailFranchise);
            return `<button class="season-chip ${s.slug === m.slug ? 'active' : ''}" data-slug="${esc(s.slug)}" title="${esc(fc.tooltip)}">${esc(fc.label)}</button>`;
          }).join('')}</div>` : ''}
        </div>`;
    }

    const comments = Array.isArray(state.detailCommunity.comments) ? state.detailCommunity.comments : [];
    const commentsHtml = `
      <div class="glass-box">
        <div style="display:flex;align-items:center;justify-content:space-between;margin-bottom:10px">
          <div style="display:inline-flex;align-items:center;gap:7px;font-weight:700">
            ${svgIcon('message', 15)}
            <span>Bình luận</span>
            <span class="win-pill">${comments.length}</span>
          </div>
          <span style="font-size:11.5px;color:var(--text-secondary)">${state.user ? esc(state.user.displayName || state.user.username) : 'Khách vô danh'}</span>
        </div>
        <div class="comment-form-card">
          ${state.user ? '' : `<input id="commentAuthorInput" class="comment-input" placeholder="Tên của bạn (tùy chọn)..." value="${esc(state.detailCommentAuthor)}" />`}
          <textarea id="commentTextInput" class="comment-textarea" placeholder="Chia sẻ cảm nghĩ của bạn về bộ phim này...">${esc(state.detailCommentText)}</textarea>
          <div style="display:flex;justify-content:space-between;align-items:center;gap:8px">
            <span style="font-size:11px;color:var(--text-secondary)">Bình luận lịch sự, không spoil nhé!</span>
            <button type="button" class="btn-accent" id="btnSubmitComment" style="padding:7px 14px;font-size:12px" ${state.detailCommunityBusy ? 'disabled' : ''}>${svgIcon('send', 13)}<span>${state.detailCommunityBusy ? 'Đang gửi...' : 'Gửi'}</span></button>
          </div>
        </div>
        <div class="comments-list">
          ${comments.length === 0
            ? `<div style="text-align:center;padding:18px 8px;font-size:12.5px;color:var(--text-secondary)">Chưa có bình luận nào. Hãy là người đầu tiên chia sẻ nhé!</div>`
            : comments.map(c => {
                const author = String(c.author || 'Khán giả');
                const initial = author.trim().charAt(0).toUpperCase() || '?';
                const isAdm = Boolean(c.isAdmin || c.isSuperAdmin);
                const roleCls = isAdm ? 'admin' : (c.isMember ? 'member' : '');
                const roleText = isAdm ? 'Admin' : (c.isMember ? 'Thành viên' : 'Khán giả');
                return `
                  <div class="comment-item">
                    <div class="comment-avatar">${esc(initial)}</div>
                    <div style="flex:1;min-width:0">
                      <div style="display:flex;align-items:center;justify-content:space-between;gap:8px;margin-bottom:4px">
                        <div style="display:flex;align-items:center;gap:6px;flex-wrap:wrap">
                          <strong style="font-size:12.5px">${esc(author)}</strong>
                          <span class="comment-role-badge ${roleCls}">${roleText}</span>
                        </div>
                        <span style="font-size:11px;color:var(--text-secondary);flex-shrink:0">${esc(formatTimeAgo(c.createdAt))}</span>
                      </div>
                      <div style="font-size:12.5px;line-height:1.48;color:var(--text-primary);word-break:break-word">${esc(c.text)}</div>
                    </div>
                  </div>`;
              }).join('')}
        </div>
      </div>`;

    const activeEpIdx = hist ? hist.episodeIndex : -1;
    const rightCol = `
      <div>
        ${franchiseHtml}
        <div class="glass-box">
          <div class="chips-row">
            ${servers.map((s, i) => `<button class="chip ${i === state.selectedServerIdx ? 'active' : ''}" data-srv-idx="${i}">${esc(formatServerLabel(s.server_name, i))}</button>`).join('')}
          </div>
          <div class="ep-toolbar">
            <div style="font-weight:700">Danh sách tập (${srv.server_data.length})</div>
            ${srv.server_data.length > 8 ? `<input id="epSearchInput" class="ep-search-input" placeholder="Lọc tập (vd: 12)..." value="${esc(state.epFilter)}" />` : ''}
          </div>
          <div class="ep-grid" id="detailEpGrid">
            ${buildEpisodeButtonsHtml(m.slug, srv.server_data, activeEpIdx)}
          </div>
        </div>
        ${commentsHtml}
        ${state.detailRelated.length ? railSectionHtml('Có thể bạn cũng thích', state.detailRelated.map(movieCardHtml).join(''), 'railRelated') : ''}
      </div>`;

    return html + `<div class="detail-layout">${leftCol}${rightCol}</div>`;
  }

  function renderSearch() {
    const topics = ['Hành động', 'Khoa học viễn tưởng', 'Hình sự', 'Tâm lý', 'Hoạt hình', 'Kinh dị'];
    const vis = state.searchResults.filter(m => !isBlocked(m.slug));
    return `
      <div class="search-bar">
        <input id="searchInput" class="search-input" placeholder="Tìm tên phim, tên gốc, diễn viên... (Ctrl+K hoặc /)" value="${esc(state.searchQuery)}" />
        <button id="btnRunSearch" class="btn-accent">Tìm</button>
      </div>
      <div class="chips-row">
        ${topics.map(t => `<button class="chip" data-search-topic="${esc(t)}">${esc(t)}</button>`).join('')}
      </div>
      ${vis.length
        ? `<div class="movie-grid" id="searchGrid">${vis.map(movieCardHtml).join('')}</div>
           ${state.searchHasMore ? `<div class="load-more-wrap"><button class="btn-glass" id="btnLoadMoreSearch" ${state.searchLoadingMore ? 'disabled' : ''}>${state.searchLoadingMore ? 'Đang tải...' : 'Tải thêm phim'}</button></div>` : ''}`
        : `<div class="glass-box" style="text-align:center;color:var(--text-secondary)">${state.searchQuery ? 'Không có kết quả phù hợp.' : 'Nhập từ khoá hoặc chọn chủ đề bên trên.'}</div>`}
    `;
  }

  let searchDebounce = null;
  async function runSearch(q) {
    state.searchQuery = q;
    state.searchPage = 1;
    state.searchHasMore = false;
    const trimmed = q.trim();
    if (!trimmed) {
      state.searchResults = [];
      render();
      return;
    }
    try {
      const r = await api(`/api/search?q=${encodeURIComponent(trimmed)}&page=1`);
      const items = r.items || [];
      state.searchResults = items;
      state.searchHasMore = items.length >= 10;
      render();
      const inp = document.getElementById('searchInput');
      if (inp) { inp.focus(); inp.setSelectionRange(inp.value.length, inp.value.length); }
    } catch {}
  }

  async function loadMoreSearch() {
    const trimmed = state.searchQuery.trim();
    if (!trimmed || state.searchLoadingMore || !state.searchHasMore) return;
    state.searchLoadingMore = true;
    const btn = document.getElementById('btnLoadMoreSearch');
    if (btn) { btn.disabled = true; btn.textContent = 'Đang tải...'; }
    try {
      const nextPage = state.searchPage + 1;
      const r = await api(`/api/search?q=${encodeURIComponent(trimmed)}&page=${nextPage}`);
      const items = r.items || [];
      const prevSlugs = new Set(state.searchResults.map(m => m.slug));
      const newItems = items.filter(m => m && m.slug && !prevSlugs.has(m.slug));
      state.searchPage = nextPage;
      state.searchResults = mergeUniqueMovies(state.searchResults, items);
      state.searchHasMore = items.length >= 10;
      appendCardsToGrid('searchGrid', 'btnLoadMoreSearch', newItems, state.searchHasMore);
    } catch {
      toast('Không tải thêm được kết quả');
      if (btn) { btn.disabled = false; btn.textContent = 'Tải thêm phim'; }
    } finally {
      state.searchLoadingMore = false;
    }
  }

  function renderLibrary() {
    const history = state.history.filter(visibleLibraryItem);
    const favorites = state.favorites.filter(visibleLibraryItem);
    const segs = [
      ['history', 'Đang xem'],
      ['favorites', 'Đã lưu'],
      ['blocked', `Đã ẩn (${state.blocked.length})`]
    ];
    let html = `<div class="seg-tabs">${segs.map(([k, l]) => `<button class="seg-btn ${state.librarySeg === k ? 'active' : ''}" data-lib-seg="${k}">${l}</button>`).join('')}</div>`;

    if (state.librarySeg === 'history') {
      if (!history.length) return html + `<div class="glass-box">Chưa có phim đang xem.</div>`;
      html += history.map(h => {
        const pct = h.duration > 1 ? Math.min(100, Math.round((h.currentTime || 0) / h.duration * 100)) : 0;
        return `
          <div class="hist-row" data-slug="${esc(h.slug)}">
            <img class="hist-thumb" loading="lazy" decoding="async" src="${esc(resolveImg(h.poster) || IMG_FALLBACK_SVG)}" alt="" />
            <div style="flex:1;min-width:0">
              <div class="movie-name">${esc(h.name || h.slug)}</div>
              <div class="movie-meta">${esc(h.episodeName || 'Tập 1')} (${pct}%)</div>
              <div class="progress-track"><div class="progress-fill" style="width:${pct}%"></div></div>
            </div>
            <button class="tb-btn" data-del-hist="${esc(h.slug)}">Xoá</button>
          </div>`;
      }).join('');
    } else if (state.librarySeg === 'favorites') {
      if (!state.user) return html + `<div class="glass-box">Đăng nhập để xem danh sách đã lưu. <button class="btn-accent" id="btnLibLogin" style="margin-left:8px">Đăng nhập</button></div>`;
      if (!favorites.length) return html + `<div class="glass-box">Chưa có phim đã lưu.</div>`;
      html += `<div class="movie-grid">${favorites.map(f => movieCardHtml({ slug: f.slug, name: f.name || f.slug, poster_url: f.poster, year: f.year, quality: f.quality, lang: f.lang })).join('')}</div>`;
    } else {
      if (!state.blocked.length) return html + `<div class="glass-box">Chưa có phim nào bị ẩn.</div>`;
      html += state.blocked.map(b => `
        <div class="hist-row">
          <img class="hist-thumb" loading="lazy" decoding="async" style="width:48px;height:68px" src="${esc(resolveImg(b.poster) || IMG_FALLBACK_SVG)}" alt="" />
          <div style="flex:1;min-width:0">
            <div class="movie-name">${esc(b.name)}</div>
            <div class="movie-meta">Đang ẩn khỏi Trang chủ & Tìm kiếm</div>
          </div>
          <button class="btn-accent" data-unblock="${esc(b.slug)}">Hiện lại</button>
        </div>`).join('');
    }
    return html;
  }

async function confirmSecretMode() {
    const steps = [
        ['Mở tab Bí mật?', 'Tab này có nội dung dành cho người trưởng thành.', 'Tiếp tục'],
        ['Bạn muốn thấy tab này trên thiết bị?', 'Khi bật, các phim đã xem từ tab này có thể xuất hiện trong Tiếp tục xem.', 'Mình hiểu'],
        ['Sẵn sàng mở tab?', 'Bạn có thể ẩn tab bất cứ lúc nào trong Cài đặt.', 'Bật Bí mật']
    ];
    const previous = document.activeElement;
    const dialog = document.createElement('dialog');
    dialog.setAttribute('aria-labelledby', 'secretConfirmTitle');
    dialog.style.cssText = 'box-sizing:border-box;width:min(440px,calc(100% - 32px));padding:24px;border:1px solid #475569;border-radius:18px;background:#172033;color:#f1f5f9;box-shadow:0 20px 80px #000b;font:inherit';
    dialog.innerHTML = '<form method="dialog"><h2 id="secretConfirmTitle" style="margin:0 0 12px"></h2><p style="line-height:1.5"></p><div style="display:flex;gap:12px;justify-content:flex-end;margin-top:22px"><button value="cancel" autofocus style="padding:10px;border-radius:9px">Hủy</button><button value="accept" style="padding:10px;border-radius:9px;background:#bfdbfe;color:#172033"></button></div></form>';
    document.body.append(dialog);
    try {
        for (const [title, message, action] of steps) {
            dialog.querySelector('h2').textContent = title;
            dialog.querySelector('p').textContent = message;
            dialog.querySelector('[value=accept]').textContent = action;
            dialog.returnValue = '';
            const accepted = await new Promise(resolve => {
                dialog.addEventListener('close', () => resolve(dialog.returnValue === 'accept'), { once: true });
                dialog.showModal();
                dialog.querySelector('[value=cancel]').focus();
            });
            if (!accepted) return false;
        }
        return true;
    } finally {
        dialog.remove();
        if (previous?.isConnected) previous.focus();
    }
}

  const secretPreference = 'maniflix_secret_mode';
  let secretEnabled = localStorage.getItem(secretPreference) === '1';
  let secretItems = null;
  let secretSettingsOpens = 0;
  let secretGenreQuery = '';
  let secretGenreItems = [];
  let secretGenreRequest = 0;
  let secretGenreMessage = '';

  async function searchSecretGenres(query) {
    const request = ++secretGenreRequest;
    secretGenreQuery = query;
    secretGenreMessage = 'Đang tải thể loại…';
    render();
    try {
      const data = await api('/api/secret/filters?kind=genre&q=' + encodeURIComponent(query));
      if (request !== secretGenreRequest || !secretEnabled || state.tab !== 'secret') return;
      secretGenreItems = data.items || [];
      secretGenreMessage = secretGenreItems.length ? '' : 'Không tìm thấy thể loại.';
    } catch (e) {
      if (request !== secretGenreRequest || !secretEnabled || state.tab !== 'secret') return;
      secretGenreMessage = 'Không tải được. Hãy thử lại.';
    }
    render();
    document.querySelector('[data-secret-genre]')?.focus();
  }
  let secretRequest = 0;
  let secretPage = 1;
  let secretTotalPages = 1;
  let secretError = false;
  let secretFilter = "";

  function visibleLibraryItem(item) {
    return secretEnabled || !(item.isSecret || /^bm-[a-z0-9]/i.test(String(item.slug || '')));
  }

  function renderSecretCatalog() {
    const pageButton = (page, label) =>
      '<button class="seg-btn" data-secret-page="' + page +
      '" data-focus-key="secret:page:' + page + '">' + label + '</button>';
    if (secretError) return '<div class="glass-box">Không thể tải danh mục. ' + pageButton(secretPage, 'Thử lại') + '</div>';
    if (!secretItems) return '<div class="glass-box">Đang tải…</div>';
    const content = secretItems.length
      ? '<div class="movie-grid">' + secretItems.map(item => movieCardHtml(item)).join('') + '</div>'
      : '<div class="glass-box">Chưa có nội dung.</div>';
    const filters = '<form id="secretGenreForm"><input class="tv-focus" aria-label="Tìm thể loại" name="query" value="' + esc(secretGenreQuery) +
      '" placeholder="Tìm thể loại"><button class="seg-btn tv-focus" type="submit">Tìm thể loại</button></form>' +
      '<div class="seg-tabs"><button class="seg-btn tv-focus" data-secret-genre="">Tất cả</button>' +
      secretGenreItems.map(tag => '<button class="seg-btn tv-focus" data-secret-genre="' + esc(tag.slug) + '">' + esc(tag.label) + '</button>').join('') +
      '</div><p role="status">' + esc(secretGenreMessage) + '</p>';
    if (secretTotalPages < 2) return filters + content;
    return filters + content + '<div class="seg-tabs">' +
      (secretPage > 1 ? pageButton(secretPage - 1, 'Trang trước') : '') +
      '<span>Trang ' + secretPage + ' / ' + secretTotalPages + '</span>' +
      (secretPage < secretTotalPages ? pageButton(secretPage + 1, 'Trang sau') : '') + '</div>';
  }

  async function loadSecretCatalog(page = 1) {
    if (!secretEnabled) return;
    const request = ++secretRequest;
    secretPage = page;
    secretError = false;
    secretItems = null;
    render();
    try {
      const data = await api('/api/secret/movies?filters=0&page=' + page + (secretFilter ? '&genre=' + encodeURIComponent(secretFilter) : ''));
      if (request !== secretRequest || !secretEnabled) return;
      if (!data || !Array.isArray(data.items)) throw new Error('Invalid catalogue response');
      secretItems = data.items;
      secretTotalPages = Math.max(1, parseInt(data.pagination && data.pagination.totalPages, 10) || 1);
    } catch (e) {
      if (request !== secretRequest || !secretEnabled) return;
      secretError = true;
    }
    if (state.tab === 'secret' && !state.detailSlug) {
      render();
      document.querySelector('#mainContent [data-secret-page]')?.focus();
    }
  }

  function renderSettings() {
    if (state.settingsSubPage === 'theme') return renderThemeSubPage();
    if (state.settingsSubPage === 'monitor') return renderMonitorSubPage();
    if (state.settingsSubPage === 'admin') {
      if (isAdminUser(state.user)) return renderAdminPanel(true);
      state.settingsSubPage = 'main';
    }

    const pal = resolvedPalette();
    const isAdmin = isAdminUser(state.user);
    return `
      <div class="settings-wrap">
        <div class="settings-section">
          <div class="settings-label">Tài khoản</div>
          <button class="s-row clickable" id="btnSecretMode" aria-pressed="${secretEnabled}">
            <span>Bí mật</span><span>${secretEnabled ? 'Bật' : 'Tắt'}</span>
          </button>
          <div class="settings-card">
            <div class="s-row clickable" id="btnSettingsAuth">
              <div>
                <div style="font-weight:700">${state.user ? esc(state.user.displayName || state.user.username) : 'Đăng nhập hoặc tạo tài khoản'}</div>
                <div class="s-sub">${state.user ? '@' + esc(state.user.username) : 'Đồng bộ tủ phim, lịch sử & giao diện'}</div>
              </div>
              <span style="display:inline-flex;align-items:center;gap:4px">${state.user ? 'Đăng xuất' : svgIcon('chevRight', 16)}</span>
            </div>
          </div>
        </div>

        <div class="settings-section">
          <div class="settings-label">${tr('Ngôn ngữ & Phụ đề', 'Language & Subtitles')}</div>
          <div class="settings-card">
            <div class="s-row">
              <span>${tr('Ngôn ngữ ứng dụng', 'App Language')}</span>
              <select id="selUiLang">
                <option value="vi" ${state.prefs.uiLang !== 'en' ? 'selected' : ''}>Tiếng Việt</option>
                <option value="en" ${state.prefs.uiLang === 'en' ? 'selected' : ''}>English</option>
              </select>
            </div>
            <div class="s-row">
              <span>${tr('Phụ đề mặc định', 'Default Subtitle')}</span>
              <select id="selDefaultSub">
                <option value="vi" ${(state.prefs.defaultSubLang || 'vi') === 'vi' ? 'selected' : ''}>Tiếng Việt</option>
                <option value="en" ${state.prefs.defaultSubLang === 'en' ? 'selected' : ''}>English</option>
                <option value="off" ${state.prefs.defaultSubLang === 'off' ? 'selected' : ''}>Tắt phụ đề</option>
              </select>
            </div>
            <div class="s-row sub-style-row" id="settingsSubStyleWrap">
              ${buildSubtitleStyleMarkup('settings', true)}
            </div>
          </div>
        </div>

        <div class="settings-section">
          <div class="settings-label">${tr('Tuỳ biến & Chẩn đoán', 'Appearance & Diagnostics')}</div>
          <div class="settings-card">
            <div class="s-row">
              <div>
                <div style="font-weight:700">Tự động bật Theme Lễ Hội</div>
                <div class="s-sub">Hiệu ứng tuyết, màu nhấn & phim theo mùa lễ hội</div>
              </div>
              <input type="checkbox" id="chkSeasonalTheme" ${state.seasonal.enabled ? 'checked' : ''} />
            </div>
            <div class="s-row clickable" data-subpage="theme">
              <div>
                <div style="font-weight:700">Giao diện & Chủ đề</div>
                <div class="s-sub">Xem trước trực tiếp (${esc(pal.presetName)} • ${pal.isLight ? 'Sáng' : 'Tối'})</div>
              </div>
              <span style="color:var(--accent);display:inline-flex">${svgIcon('chevRight', 16)}</span>
            </div>
            <div class="s-row clickable" data-subpage="monitor">
              <div>
                <div style="font-weight:700">Kiểm tra mạng & Thiết bị</div>
                <div class="s-sub">CPU, RAM, ổ đĩa & đo tốc độ mạng</div>
              </div>
              <span style="color:var(--accent);display:inline-flex">${svgIcon('chevRight', 16)}</span>
            </div>
            ${isAdmin ? `
            <div class="s-row clickable" data-subpage="admin">
              <div>
                <div style="font-weight:700;display:inline-flex;align-items:center;gap:6px">${svgIcon('shield', 15)}<span>Quản trị hệ thống (Admin)</span></div>
                <div class="s-sub">Thông báo, người dùng, bình luận, QC & hệ thống</div>
              </div>
              <span style="color:var(--accent);display:inline-flex">${svgIcon('chevRight', 16)}</span>
            </div>` : ''}
          </div>
        </div>

        <div class="settings-section">
          <div class="settings-label">Trình phát & Bố cục</div>
          <div class="settings-card">
            <div class="s-row">
              <span>Tự cắt đoạn quảng cáo</span>
              <input type="checkbox" id="chkAutoAds" ${state.prefs.autoCutAds ? 'checked' : ''} />
            </div>
            <div class="s-row">
              <span>Mở đầu & kết thúc (TheIntroDB)</span>
              <select id="selIntroSkip">
                <option value="button" ${state.prefs.introSkip === 'button' ? 'selected' : ''}>Hiện nút bỏ qua</option>
                <option value="auto" ${state.prefs.introSkip === 'auto' ? 'selected' : ''}>Tự động bỏ qua</option>
                <option value="off" ${state.prefs.introSkip === 'off' ? 'selected' : ''}>Tắt</option>
              </select>
            </div>
            <div class="s-row">
              <span>Tự chuyển tập tiếp theo</span>
              <input type="checkbox" id="chkAutoNext" ${state.prefs.autoNext ? 'checked' : ''} />
            </div>
            <div class="s-row">
              <span>Số cột cửa sổ nhỏ</span>
              <select id="selPhoneCols">
                <option value="2" ${state.prefs.phoneCols === 2 ? 'selected' : ''}>2 cột</option>
                <option value="3" ${state.prefs.phoneCols === 3 ? 'selected' : ''}>3 cột</option>
              </select>
            </div>
          </div>
        </div>

        <div class="settings-section">
          <div class="settings-label">${tr('Ứng dụng', 'Application')}</div>
          <div class="settings-card">
            <div class="s-row"><span>${tr('Phiên bản', 'Version')}</span><span class="s-sub">${APP_VERSION} (Build ${APP_BUILD})</span></div>
            <div class="s-row clickable" id="btnCheckUpdates">
              <div>
                <div style="font-weight:700">${tr('Kiểm tra cập nhật', 'Check for Updates')}</div>
                <div class="s-sub" id="updateStatusText">${esc(state.updateStatus || tr('Nhấn để kiểm tra phiên bản mới nhất', 'Click to check for the latest release'))}</div>
              </div>
              <span class="win-pill" style="color:var(--accent);border-color:color-mix(in srgb, var(--accent) 45%, transparent)">${state.updateChecking ? tr('Đang kiểm tra...', 'Checking...') : tr('Kiểm tra', 'Check')}</span>
            </div>
            <div class="s-row clickable" id="btnResetPrefs"><span style="color:#ff453a;font-weight:600">${tr('Đặt lại mặc định', 'Reset to Defaults')}</span></div>
          </div>
        </div>
      </div>`;
  }

  function normalizeAdminMarkers(raw) {
    if (!raw) return [];
    if (Array.isArray(raw)) return raw;
    const out = [];
    if (typeof raw === 'object') {
      for (const [sKey, eps] of Object.entries(raw)) {
        if (eps && typeof eps === 'object') {
          for (const [eKey, mList] of Object.entries(eps)) {
            if (Array.isArray(mList)) {
              for (const m of mList) out.push(Object.assign({}, m, { slug: m.slug || sKey, ep: m.ep || eKey }));
            }
          }
        }
      }
    }
    return out;
  }

  async function loadAdminSection(subKey) {
    if (!isAdminUser(state.user)) return;
    const key = subKey || state.admin.subTab || 'notify';
    state.admin.subTab = key;
    state.admin.loading = true;
    state.admin.error = '';
    if (state.tab === 'admin' || (state.tab === 'settings' && state.settingsSubPage === 'admin')) {
      render();
    }
    try {
      if (key === 'notify') {
        const d = await api('/api/admin/announcements', { cache: 'no-store' });
        state.admin.announcements = Array.isArray(d?.announcements) ? d.announcements : [];
      } else if (key === 'users') {
        const d = await api('/api/admin/users', { cache: 'no-store' });
        state.admin.users = Array.isArray(d?.users) ? d.users : [];
      } else if (key === 'comments') {
        const d = await api('/api/admin/comments', { cache: 'no-store' });
        state.admin.comments = Array.isArray(d?.comments) ? d.comments : [];
      } else if (key === 'ads') {
        const [rep, mk] = await Promise.all([
          api('/api/admin/reports', { cache: 'no-store' }).catch(() => ({ reports: [] })),
          api('/api/admin/markers', { cache: 'no-store' }).catch(() => ({ markers: [] }))
        ]);
        state.admin.reports = Array.isArray(rep?.reports) ? rep.reports : [];
        state.admin.markers = normalizeAdminMarkers(mk?.markers);
      } else if (key === 'system') {
        state.admin.system = await api('/api/admin/system', { cache: 'no-store' });
      }
    } catch (e) {
      state.admin.error = e.message || 'Không thể tải dữ liệu quản trị';
    } finally {
      state.admin.loading = false;
      if (state.tab === 'admin' || (state.tab === 'settings' && state.settingsSubPage === 'admin')) {
        render();
      }
    }
  }

  function renderAdminPanel(showBackBtn = false) {
    if (!isAdminUser(state.user)) {
      return `<div class="glass-box">Bạn không có quyền truy cập khu vực này.</div>`;
    }
    const sub = state.admin.subTab || 'notify';
    const subTabs = [
      ['notify', 'Thông báo'],
      ['users', 'Người dùng'],
      ['comments', 'Bình luận'],
      ['ads', 'QC & Mốc cắt'],
      ['system', 'Hệ thống']
    ];
    let bodyHtml = '';
    if (state.admin.loading) {
      bodyHtml = `<div class="admin-card" style="text-align:center;color:var(--text-secondary)">Đang tải dữ liệu...</div>`;
    } else if (state.admin.error) {
      bodyHtml = `<div class="admin-card" style="color:#ff453a">${esc(state.admin.error)} <button class="admin-btn" id="btnAdminRetry" style="margin-left:8px">Thử lại</button></div>`;
    } else if (sub === 'notify') {
      const list = state.admin.announcements || [];
      bodyHtml = `
        <div class="admin-card" style="display:flex;flex-direction:column;gap:8px">
          <div style="font-size:13px;font-weight:800">Đăng thông báo toàn hệ thống</div>
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:8px">
            <select id="admNotifLevel" class="admin-input">
              <option value="info">Thông tin (Xanh dương)</option>
              <option value="important">Quan trọng (Đỏ cam)</option>
              <option value="warn">Cảnh báo (Vàng cam)</option>
              <option value="maintenance">Bảo trì (Tím)</option>
            </select>
            <input id="admNotifTitle" class="admin-input" placeholder="Tiêu đề ngắn (tùy chọn)" />
          </div>
          <textarea id="admNotifMsg" class="admin-input" rows="2" placeholder="Nhập nội dung thông báo gửi tới Web & App..."></textarea>
          <div style="display:grid;grid-template-columns:1.3fr 0.7fr;gap:8px">
            <input id="admNotifLink" class="admin-input" placeholder="Link đính kèm (tùy chọn)" />
            <button type="button" id="btnAdmSendNotif" class="admin-btn primary">Phát thông báo</button>
          </div>
        </div>
        ${list.length === 0
          ? `<div class="admin-card" style="text-align:center;color:var(--text-secondary)">Chưa có thông báo nào.</div>`
          : list.map(a => `
            <div class="admin-row">
              <div style="flex:1;min-width:0">
                <div style="display:flex;align-items:center;gap:6px;margin-bottom:4px">
                  <span class="admin-badge ${a.active ? 'ok' : ''}">${a.active ? 'ĐANG BẬT' : 'ĐÃ TẮT'}</span>
                  <span style="font-size:11px;color:var(--text-secondary);text-transform:uppercase">${esc(a.level || 'info')}</span>
                </div>
                <div style="word-break:break-word">${a.title ? `<strong>${esc(a.title)}:</strong> ` : ''}${esc(a.message)}</div>
              </div>
              <div style="display:flex;gap:6px;flex-shrink:0">
                <button type="button" class="admin-btn" data-adm-tog="${esc(a.id)}">${a.active ? 'Tắt' : 'Bật'}</button>
                <button type="button" class="admin-btn danger" data-adm-del="${esc(a.id)}">Xóa</button>
              </div>
            </div>`).join('')}`;
    } else if (sub === 'users') {
      const users = state.admin.users || [];
      bodyHtml = users.length === 0
        ? `<div class="admin-card" style="text-align:center;color:var(--text-secondary)">Chưa có tài khoản nào.</div>`
        : users.map(u => `
          <div class="admin-row">
            <div style="flex:1;min-width:0">
              <div style="display:flex;align-items:center;gap:6px;flex-wrap:wrap">
                <strong>${esc(u.displayName || u.username)}</strong>
                <span style="color:var(--text-secondary);font-size:11.5px">@${esc(u.username)}</span>
                ${u.isSuperAdmin ? `<span class="admin-badge super">SUPER ADMIN</span>` : (u.isAdmin ? `<span class="admin-badge warn">ADMIN</span>` : '')}
                ${u.commentBanned ? `<span class="admin-badge danger">Khóa BL</span>` : ''}
                ${u.banned ? `<span class="admin-badge danger">Khóa TK</span>` : ''}
              </div>
            </div>
            ${u.isSuperAdmin ? `<span style="font-size:11.5px;color:var(--text-secondary)">Cố định</span>` : `
            <div style="display:flex;gap:6px;flex-wrap:wrap">
              <button type="button" class="admin-btn" data-adm-urole="${esc(u.username)}" data-val="${u.isAdmin ? '0' : '1'}">${u.isAdmin ? 'Hạ quyền' : 'Cấp Admin'}</button>
              <button type="button" class="admin-btn" data-adm-umute="${esc(u.username)}" data-val="${u.commentBanned ? '0' : '1'}">${u.commentBanned ? 'Mở BL' : 'Khóa BL'}</button>
              <button type="button" class="admin-btn danger" data-adm-uban="${esc(u.username)}" data-val="${u.banned ? '0' : '1'}">${u.banned ? 'Mở TK' : 'Khóa TK'}</button>
            </div>`}
          </div>`).join('');
    } else if (sub === 'comments') {
      const list = state.admin.comments || [];
      bodyHtml = list.length === 0
        ? `<div class="admin-card" style="text-align:center;color:var(--text-secondary)">Chưa có bình luận nào.</div>`
        : list.map(c => `
          <div class="admin-row">
            <div style="flex:1;min-width:0">
              <div style="font-size:11.5px;color:var(--text-secondary);margin-bottom:3px"><strong style="color:var(--text-primary)">${esc(c.author || 'Khán giả')}</strong> • ${esc(c.slug)}</div>
              <div style="word-break:break-word">${esc(c.text)}</div>
            </div>
            <button type="button" class="admin-btn danger" data-adm-delcmt="${esc(c.id)}" data-adm-delslug="${esc(c.slug)}">Xóa</button>
          </div>`).join('');
    } else if (sub === 'ads') {
      const reports = state.admin.reports || [];
      const markers = state.admin.markers || [];
      bodyHtml = `
        <div class="admin-card">
          <div style="display:flex;align-items:center;justify-content:space-between;margin-bottom:10px">
            <div>
              <div style="font-size:13px;font-weight:800">Báo cáo QC chờ duyệt (${reports.length})</div>
              <div style="font-size:11px;color:var(--text-secondary)">Duyệt hoặc từ chối mốc cắt do người dùng gửi</div>
            </div>
          </div>
          ${reports.length === 0
            ? `<div style="font-size:12px;color:var(--text-secondary);padding:6px 0">Không có báo cáo QC nào đang chờ duyệt.</div>`
            : reports.map(r => {
                const rType = r.type || 'ad';
                const rMode = r.mode || (rType === 'ad' ? 'cut' : (rType === 'credit' ? 'mark' : 'skip'));
                return `
                  <div class="admin-row">
                    <div style="flex:1;min-width:0">
                      <div style="font-weight:700">${esc(r.slug)} • Tập ${esc(r.ep)}</div>
                      <div style="font-size:11.5px;color:var(--text-secondary)">${formatTime(Number(r.start) || 0)} – ${formatTime(Number(r.end) || 0)} (${esc(r.label || 'QC')})</div>
                    </div>
                    <div style="display:flex;align-items:center;gap:6px;flex-wrap:wrap">
                      <select id="admRepType_${esc(r.id)}" style="font-size:11px">
                        <option value="ad" ${rType === 'ad' ? 'selected' : ''}>Quảng cáo</option>
                        <option value="intro" ${rType === 'intro' ? 'selected' : ''}>Intro</option>
                        <option value="outro" ${rType === 'outro' ? 'selected' : ''}>Outro</option>
                        <option value="credit" ${rType === 'credit' ? 'selected' : ''}>Credit</option>
                        <option value="recap" ${rType === 'recap' ? 'selected' : ''}>Recap</option>
                      </select>
                      <select id="admRepMode_${esc(r.id)}" style="font-size:11px">
                        <option value="cut" ${rMode === 'cut' ? 'selected' : ''}>Cắt bỏ</option>
                        <option value="skip" ${rMode === 'skip' ? 'selected' : ''}>Skip</option>
                        <option value="mark" ${rMode === 'mark' ? 'selected' : ''}>Đánh dấu</option>
                      </select>
                      <button type="button" class="admin-btn primary" data-adm-repact="approve" data-adm-repid="${esc(r.id)}">Duyệt</button>
                      <button type="button" class="admin-btn danger" data-adm-repact="reject" data-adm-repid="${esc(r.id)}">Từ chối</button>
                    </div>
                  </div>`;
              }).join('')}
        </div>
        <div class="admin-card">
          <div style="font-size:13px;font-weight:800;margin-bottom:8px">Thêm Mốc Cắt QC / Intro</div>
          <div style="display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:8px;margin-bottom:8px">
            <input id="admMkSlug" class="admin-input" placeholder="Slug phim (vd: dao-hai-tac)" />
            <input id="admMkEp" class="admin-input" placeholder="Tập (vd: 1)" />
            <select id="admMkType" class="admin-input">
              <option value="ad">Quảng cáo (Ad)</option>
              <option value="intro">Mở đầu (Intro)</option>
              <option value="outro">Kết thúc (Outro)</option>
            </select>
            <input id="admMkLabel" class="admin-input" placeholder="Nhãn hiển thị" />
            <input id="admMkStart" type="number" step="0.1" class="admin-input" placeholder="Bắt đầu (giây)" />
            <input id="admMkEnd" type="number" step="0.1" class="admin-input" placeholder="Kết thúc (giây)" />
          </div>
          <button type="button" id="btnAdmAddMarker" class="admin-btn primary" style="width:100%">Thêm mốc thời gian</button>
        </div>
        <div class="admin-card">
          <div style="font-size:13px;font-weight:800;margin-bottom:8px">Mốc Ad & Intro đã lưu (${markers.length})</div>
          ${markers.length === 0
            ? `<div style="font-size:12px;color:var(--text-secondary)">Chưa có marker nào.</div>`
            : markers.slice(0, 60).map(m => `
              <div class="admin-row">
                <div style="flex:1;min-width:0">
                  <strong>${esc(m.slug)}</strong> <span style="color:var(--text-secondary)">(Tập ${esc(m.ep)})</span>
                  <span class="admin-badge ${m.type === 'intro' ? 'ok' : 'warn'}" style="margin:0 6px">${esc(m.type || 'ad')}</span>
                  <span>${formatTime(Number(m.start) || 0)} – ${formatTime(Number(m.end) || 0)}</span>
                  ${m.label ? `<span style="color:var(--text-secondary);margin-left:6px">(${esc(m.label)})</span>` : ''}
                </div>
                <button type="button" class="admin-btn danger" data-adm-delmk-slug="${esc(m.slug)}" data-adm-delmk-ep="${esc(m.ep)}" data-adm-delmk-start="${esc(m.start)}">Xóa</button>
              </div>`).join('')}
        </div>`;
    } else {
      const sys = state.admin.system || {};
      const fundOn = sys.fundBannerEnabled !== false;
      bodyHtml = `
        <div class="kpi-grid">
          <div class="kpi-card"><div class="kpi-lbl">Uptime Server</div><div class="kpi-val">${Math.floor((sys.uptimeSec || 0) / 60)} phút</div></div>
          <div class="kpi-card"><div class="kpi-lbl">RAM Server</div><div class="kpi-val">${sys.rssMb || 0} MB</div></div>
          <div class="kpi-card"><div class="kpi-lbl">Thành viên</div><div class="kpi-val">${sys.usersCount || 0}</div></div>
          <div class="kpi-card"><div class="kpi-lbl">Bình luận</div><div class="kpi-val">${sys.commentsCount || 0}</div></div>
        </div>
        <div class="admin-card" style="display:flex;flex-wrap:wrap;gap:10px">
          <button type="button" id="btnAdmFundToggle" class="admin-btn" style="flex:1" data-fund-next="${fundOn ? '0' : '1'}">Banner Góp quỹ: ${fundOn ? 'BẬT' : 'TẮT'}</button>
          <button type="button" id="btnAdmClearCache" class="admin-btn primary" style="flex:1">Xóa Cache Phim Ngay</button>
        </div>`;
    }

    return `
      <div class="admin-wrap">
        <div style="display:flex;align-items:center;justify-content:space-between;flex-wrap:wrap;gap:10px;margin-bottom:12px">
          <div style="display:flex;align-items:center;gap:10px">
            ${showBackBtn ? `<button class="detail-back" style="margin:0" data-subpage="main">${svgIcon('back', 14)}<span>Cài đặt</span></button>` : ''}
            <h3 style="margin:0;display:inline-flex;align-items:center;gap:8px">${svgIcon('shield', 18)}<span>Quản trị hệ thống</span></h3>
          </div>
          <button type="button" id="btnAdmRefresh" class="admin-btn">${svgIcon('refresh', 13)}<span>Làm mới</span></button>
        </div>
        <div class="admin-subtabs">
          ${subTabs.map(([k, lbl]) => `<button type="button" class="admin-subbtn ${sub === k ? 'active' : ''}" data-adm-sub="${k}">${esc(lbl)}</button>`).join('')}
        </div>
        ${bodyHtml}
      </div>`;
  }

  function renderThemeSubPage() {
    const pal = resolvedPalette();
    const txt = pal.isLight ? '#16161C' : '#F5F5F7';
    const subTxt = pal.isLight ? '#5C5C69' : '#A4A4AD';
    const polKey = pal.isLight ? 'light' : 'dark';
    const previewBorder = pal.isLight ? 'rgba(0,0,0,0.10)' : 'rgba(255,255,255,0.12)';
    return `
      <div class="settings-wrap">
        <button class="detail-back" data-subpage="main">${svgIcon('back', 14)}<span>Cài đặt</span></button>
        <h3 style="margin:0 0 12px">Giao diện & Chủ đề</h3>

        <div class="taurus-frame" style="background:${pal.bg};color:${txt}">
          <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:8px">
            <span style="font-size:11px;font-weight:700;color:${subTxt}">XEM TRƯỚC TRỰC TIẾP • ${esc(pal.presetName.toUpperCase())}</span>
            <span style="font-size:10.5px;padding:2px 8px;border-radius:999px;background:${pal.accent};color:${pal.accentInk};font-weight:700">${pal.isLight ? 'SÁNG' : 'TỐI'}</span>
          </div>
          <div class="taurus-hero" style="border-color:${previewBorder}">
            <div style="font-size:9.5px;font-weight:800;color:${pal.accent};margin-bottom:3px">PHIM MỚI / FHD</div>
            <div style="font-size:15px;font-weight:800;margin-bottom:8px">Thanh Gươm Diệt Quỷ</div>
            <div style="display:flex;gap:8px">
              <span style="display:inline-flex;align-items:center;gap:5px;background:${pal.accent};color:${pal.accentInk};padding:5px 12px;border-radius:999px;font-size:11px;font-weight:700">${svgIcon('play', 11)}<span>Xem ngay</span></span>
              <span style="display:inline-flex;align-items:center;gap:5px;background:${pal.surface};color:${txt};padding:5px 12px;border-radius:999px;font-size:11px;font-weight:600;border:1px solid ${previewBorder}">${svgIcon('plus', 11)}<span>Tủ phim</span></span>
            </div>
          </div>
          <div class="taurus-cards">
            <div class="taurus-card" style="background:${pal.surface};border-color:${previewBorder}">
              <div class="taurus-poster" style="background:linear-gradient(135deg,${pal.accent}55,${pal.surface})"></div>
              <div style="font-size:11.5px;font-weight:700">Interstellar</div>
              <div style="font-size:10px;color:${subTxt}">2014 / Vietsub</div>
            </div>
            <div class="taurus-card" style="background:${pal.surface};border-color:${previewBorder}">
              <div class="taurus-poster" style="background:linear-gradient(135deg,${pal.accent2}55,${pal.surface})"></div>
              <div style="font-size:11.5px;font-weight:700">Dune: Part Two</div>
              <div style="font-size:10px;color:${subTxt}">2024 / FHD</div>
            </div>
          </div>
          <div class="taurus-nav" style="background:${pal.surface};border-color:${previewBorder}">
            <span style="color:${pal.accent}">Trang chủ</span>
            <span style="color:${subTxt}">Tìm kiếm</span>
            <span style="color:${subTxt}">Tủ phim</span>
            <span style="color:${subTxt}">Cài đặt</span>
          </div>
        </div>

        <div class="settings-card">
          <div class="s-row">
            <span>Chế độ giao diện</span>
            <div class="seg-tabs" style="grid-template-columns:repeat(2,1fr);margin:0;min-width:168px">
              <button type="button" class="seg-btn ${!pal.isLight ? 'active' : ''}" data-theme-polarity="dark">Tối</button>
              <button type="button" class="seg-btn ${pal.isLight ? 'active' : ''}" data-theme-polarity="light">Sáng</button>
            </div>
          </div>
          <div class="s-row" style="flex-direction:column;align-items:stretch">
            <div style="font-size:12px;color:var(--text-secondary);margin-bottom:8px">6 Bộ chủ đề Editorial Noir</div>
            <div class="theme-preset-grid">
              ${THEME_PRESETS.map(pr => {
                const pColors = pr[polKey];
                const isAct = pal.presetId === pr.id;
                return `<button type="button" class="theme-preset-btn ${isAct ? 'active' : ''}" data-preset="${pr.id}">
                  <span class="theme-preset-swatch" style="background:${pColors.bg}"><span class="theme-preset-swatch-dot" style="background:${pColors.accent}"></span></span>
                  <span>${esc(pr.name)}</span>
                </button>`;
              }).join('')}
            </div>
          </div>
          <div class="s-row"><span>Màu nhấn chính (Accent)</span><input type="color" id="pickAccent" value="${esc(pal.accent)}" /></div>
          <div class="s-row"><span>Màu nhấn phụ (Accent 2)</span><input type="color" id="pickAccent2" value="${esc(pal.accent2)}" /></div>
          <div class="s-row"><span>Màu nền tuỳ chỉnh</span><input type="color" id="pickBg" value="${esc(pal.bg)}" /></div>
          <div class="s-row"><span>Màu thẻ / bề mặt</span><input type="color" id="pickSurface" value="${esc(pal.surface)}" /></div>
          <div class="s-row"><span>Ánh nền theo ảnh phim</span><input type="checkbox" id="chkAmbient" ${state.prefs.ambient?'checked':''} /></div>
          <div class="s-row"><span>Tự động bật Theme Lễ Hội</span><input type="checkbox" id="chkSeasonalThemeSub" ${state.seasonal.enabled ? 'checked' : ''} /></div>
          ${state.user ? `<div class="s-row clickable" id="btnSyncTheme"><span style="display:inline-flex;align-items:center;gap:6px;color:var(--accent);font-weight:700">${svgIcon('cloudUp', 15)}<span>Đồng bộ lên tài khoản</span></span></div>` : ''}
        </div>
      </div>`;
  }

  function getActiveGamepadLabel() {
    if (!navigator.getGamepads) return '';
    try {
      const pads = navigator.getGamepads() || [];
      for (let i = 0; i < pads.length; i++) {
        if (pads[i] && pads[i].connected) {
          return String(pads[i].id || 'Gamepad').replace(/\s*\([^)]*\)\s*/g, ' ').trim() || 'Tay cầm 60fps';
        }
      }
    } catch {}
    return '';
  }

  function renderMonitorSubPage(showBackBtn = true) {
    const si = state.monitor.sysinfo;
    const ns = state.monitor.netStats;
    const dl = state.monitor.dlMbps;
    const ul = state.monitor.ulMbps;
    const ping = state.monitor.pingMs;
    const jitter = state.monitor.jitterMs;

    const score = Math.min(100, Math.round(
      Math.min(55, dl * 1.4) +
      Math.max(0, 25 - Math.min(25, ping / 6)) +
      (si ? Math.min(20, si.cpuLogicalCores * 2) : 10)
    ));
    const t720 = dl >= 5;
    const t1080 = dl >= 12;
    const t4k = dl >= 28 && (!si || si.totalRamMb >= 6000);

    let osDisplay = '...';
    if (si) {
      const nameStr = String(si.osName || '').trim();
      const verStr = String(si.osVersion || '').trim();
      const archStr = si.arch ? ` (${si.arch})` : '';
      if (verStr && verStr !== 'Unknown' && !nameStr.toLowerCase().includes(verStr.toLowerCase())) {
        osDisplay = `${nameStr} ${verStr}${archStr}`;
      } else {
        osDisplay = `${nameStr || 'Linux / Desktop'}${archStr}`;
      }
    }
    const kernelDisplay = si ? (si.kernelVersion || 'Mặc định hệ thống') : '...';
    const runtimeDisplay = si ? (si.runtime || 'Native WebView') : '...';
    const dpiScale = si && si.window && si.window.scaleFactor ? si.window.scaleFactor : (window.devicePixelRatio || 1);
    const gpLabel = getActiveGamepadLabel();

    return `
      <div class="settings-wrap" style="max-width:980px">
        <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:8px;margin-bottom:12px">
          <div style="display:flex;align-items:center;gap:8px">
            ${showBackBtn ? `<button class="detail-back" style="margin:0" data-subpage="main">${svgIcon('back', 14)}<span>Cài đặt</span></button>` : ''}
            <h3 style="margin:0">Kiểm tra mạng & Thiết bị</h3>
            <span class="win-pill" style="color:#30D158;border-color:#30D158">LIVE</span>
          </div>
          <div style="display:flex;gap:8px">
            <button class="tb-btn ${state.monitor.liveProbe ? 'active' : ''}" id="btnToggleProbe">Live Probe: ${state.monitor.liveProbe ? 'BẬT' : 'TẮT'}</button>
            <button class="btn-accent" id="btnRunSpeedtest" ${state.monitor.testing ? 'disabled' : ''}>${state.monitor.testing ? 'Đang đo...' : 'Đo Speedtest Ngay'}</button>
          </div>
        </div>

        <div class="kpi-grid">
          <div class="kpi-card"><div class="kpi-lbl">Tải xuống</div><div class="kpi-val" style="color:#30D158">${dl.toFixed(1)} Mbps</div></div>
          <div class="kpi-card"><div class="kpi-lbl">Tải lên</div><div class="kpi-val" style="color:#0A84FF">${ul.toFixed(1)} Mbps</div></div>
          <div class="kpi-card"><div class="kpi-lbl">Ping / Jitter</div><div class="kpi-val">${Math.round(ping)} / ${Math.round(jitter)} ms</div></div>
          <div class="kpi-card"><div class="kpi-lbl">RAM Tiến trình / CPU</div><div class="kpi-val">${si ? si.processRssMb.toFixed(0) : '--'} MB (${si ? si.cpuUsagePct.toFixed(0) : '0'}%)</div></div>
        </div>

        <div class="charts-grid">
          <div class="chart-box">
            <div style="font-size:12px;font-weight:700;margin-bottom:6px">Băng thông Tải xuống / Tải lên (Mbps)</div>
            <canvas id="canvasNetSpeed" width="420" height="135"></canvas>
          </div>
          <div class="chart-box">
            <div style="font-size:12px;font-weight:700;margin-bottom:6px">Ping (ms) & Server CPU (%)</div>
            <canvas id="canvasPingLoad" width="420" height="135"></canvas>
          </div>
        </div>

        <div class="glass-box">
          <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:8px">
            <strong>Sức Tải Tối Đa Của Máy & Mạng</strong>
            <span style="font-weight:800;color:var(--accent)">${score}%</span>
          </div>
          <div class="progress-track" style="height:8px;margin-bottom:10px"><div class="progress-fill" style="width:${score}%"></div></div>
          <div style="display:flex;gap:8px;flex-wrap:wrap">
            <span class="chip ${t720?'active':''}" style="display:inline-flex;align-items:center;gap:4px"><span>720p HD</span>${t720?svgIcon('check',12):''}</span>
            <span class="chip ${t1080?'active':''}" style="display:inline-flex;align-items:center;gap:4px"><span>1080p60 FHD</span>${t1080?svgIcon('check',12):''}</span>
            <span class="chip ${t4k?'active':''}" style="display:inline-flex;align-items:center;gap:4px"><span>2K / 4K HDR</span>${t4k?svgIcon('check',12):''}</span>
          </div>
        </div>

        <div class="spec-grid">
          <div class="glass-box">
            <div style="font-weight:700;margin-bottom:8px">Phần cứng & Môi trường</div>
            <div class="spec-kv"><span>Hệ điều hành</span><strong>${esc(osDisplay)}</strong></div>
            <div class="spec-kv"><span>Nhân Kernel</span><strong>${esc(kernelDisplay)}</strong></div>
            <div class="spec-kv"><span>Runtime hiển thị</span><strong>${esc(runtimeDisplay)}</strong></div>
            <div class="spec-kv"><span>CPU</span><strong>${si ? esc(si.cpuBrand) : '...'}</strong></div>
            <div class="spec-kv"><span>Nhân CPU</span><strong>${si ? `${si.cpuPhysicalCores} vật lý / ${si.cpuLogicalCores} luồng` : '...'}</strong></div>
            <div class="spec-kv"><span>RAM Hệ thống</span><strong>${si ? `${(si.usedRamMb/1024).toFixed(1)} / ${(si.totalRamMb/1024).toFixed(1)} GB (Trống ${(si.freeRamMb/1024).toFixed(1)} GB)` : '...'}</strong></div>
            <div class="spec-kv"><span>Ổ đĩa (${si ? esc(si.diskMount || '/') : '/'})</span><strong>${si ? `Trống ${si.diskFreeGb} / ${si.diskTotalGb} GB` : '...'}</strong></div>
            <div class="spec-kv"><span>Cửa sổ & HiDPI</span><strong>${si ? `${si.window.width}x${si.window.height} @ ${si.window.refreshRateHz} Hz (${Number(dpiScale).toFixed(2)}x)` : '...'}</strong></div>
            <div class="spec-kv"><span>Tay cầm (Gamepad)</span><strong>${gpLabel ? esc(gpLabel) : 'Chế độ chờ (0% CPU)'}</strong></div>
          </div>
          <div class="glass-box">
            <div style="font-weight:700;margin-bottom:8px">Máy chủ & Mạng (phim.maniakov.bond)</div>
            <div class="spec-kv"><span>Trạng thái API</span><strong>${ns && ns.ok ? 'Trực tuyến (OK)' : 'Đang kết nối...'}</strong></div>
            <div class="spec-kv"><span>Server RX / TX</span><strong>${ns ? `${ns.rxMbps} / ${ns.txMbps} Mbps` : '...'}</strong></div>
            <div class="spec-kv"><span>Peak RX / TX</span><strong>${ns ? `${ns.peakRxMbps} / ${ns.peakTxMbps} Mbps` : '...'}</strong></div>
            <div class="spec-kv"><span>Server CPU / RAM</span><strong>${ns ? `${ns.cpuPct}% / ${ns.memPct}%` : '...'}</strong></div>
            <div class="spec-kv"><span>Yêu cầu đang xử lý</span><strong>${ns ? `${ns.activeRequests} active (${ns.reqPerSec}/s)` : '...'}</strong></div>
            <div class="spec-kv"><span>Uptime Server</span><strong>${ns ? `${Math.floor(ns.uptimeSec / 60)} phút` : '...'}</strong></div>
          </div>
        </div>
      </div>`;
  }

  function drawChart(canvasId, seriesA, seriesB, colorA, colorB) {
    const c = document.getElementById(canvasId);
    if (!c) return;
    const ctx = c.getContext('2d');
    const w = c.width, h = c.height;
    ctx.clearRect(0, 0, w, h);
    ctx.strokeStyle = 'rgba(255,255,255,0.08)';
    for (let i = 1; i < 4; i++) {
      const y = (h / 4) * i;
      ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(w, y); ctx.stroke();
    }
    const maxVal = Math.max(10, ...seriesA, ...seriesB);
    const plot = (arr, color) => {
      if (arr.length < 2) return;
      ctx.strokeStyle = color; ctx.lineWidth = 2.2;
      ctx.beginPath();
      arr.forEach((v, idx) => {
        const x = (idx / Math.max(1, arr.length - 1)) * (w - 8) + 4;
        const y = h - 8 - (v / maxVal) * (h - 18);
        if (idx === 0) ctx.moveTo(x, y); else ctx.lineTo(x, y);
      });
      ctx.stroke();
    };
    plot(seriesA, colorA);
    plot(seriesB, colorB);
  }

  function isMonitorVisible() {
    return !state.detailSlug && (state.tab === 'monitor' || (state.tab === 'settings' && state.settingsSubPage === 'monitor'));
  }

  function refreshMonitorChartsIfVisible() {
    if (isMonitorVisible()) {
      render();
    }
  }

  async function measurePingJitter() {
    const runProbeSet = async (makeUrl) => {
      const warm = await fetch(makeUrl('warm'), { cache: 'no-store' });
      if (!warm.ok) throw new Error('Ping warmup failed');
      await warm.arrayBuffer();
      const samples = [];
      for (let i = 0; i < 4; i++) {
        const t0 = performance.now();
        const r = await fetch(makeUrl(i), { cache: 'no-store' });
        if (!r.ok) throw new Error('Ping probe failed');
        await r.arrayBuffer();
        samples.push(Math.max(0.5, performance.now() - t0));
      }
      const avgPing = samples.reduce((a, b) => a + b, 0) / samples.length;
      let jitterSum = 0;
      for (let i = 1; i < samples.length; i++) jitterSum += Math.abs(samples[i] - samples[i - 1]);
      const jitter = samples.length > 1 ? jitterSum / (samples.length - 1) : 0;
      return { pingMs: avgPing, jitterMs: jitter };
    };

    try {
      return await runProbeSet(k => `https://speed.cloudflare.com/__down?bytes=0&_t=${Date.now()}_${k}_${Math.random()}`);
    } catch {
      return await runProbeSet(k => `/api/net-probe?kb=1&_t=${Date.now()}_${k}`);
    }
  }

  async function readStreamBytes(res) {
    if (res.body && typeof res.body.getReader === 'function') {
      const reader = res.body.getReader();
      let total = 0;
      while (true) {
        const { done, value } = await reader.read();
        if (done) break;
        if (value) total += value.byteLength;
      }
      return total;
    }
    const buf = await res.arrayBuffer();
    return buf.byteLength;
  }

  async function measureParallelDownload(urls) {
    const responses = await Promise.all(urls.map(u => fetch(u, { cache: 'no-store' })));
    for (const r of responses) {
      if (!r.ok) throw new Error('Download stream HTTP ' + r.status);
    }
    const t0 = performance.now();
    const counts = await Promise.all(responses.map(readStreamBytes));
    const elapsedSec = Math.max(0.05, (performance.now() - t0) / 1000);
    const totalBytes = counts.reduce((a, b) => a + b, 0);
    return (totalBytes * 8) / (elapsedSec * 1_000_000);
  }

  async function measureDownloadSpeed(streamsCount = 4, cfBytes = 6000000, fallbackKb = 2048) {
    try {
      const cfUrls = Array.from({ length: streamsCount }, (_, i) =>
        `https://speed.cloudflare.com/__down?bytes=${cfBytes}&_r=${Date.now()}_${i}_${Math.random()}`
      );
      return await measureParallelDownload(cfUrls);
    } catch {
      const fbUrls = Array.from({ length: streamsCount }, (_, i) =>
        `/api/net-probe?kb=${fallbackKb}&_r=${Date.now()}_${i}_${Math.random()}`
      );
      return await measureParallelDownload(fbUrls);
    }
  }

  async function measureUploadSpeed() {
    const postStreams = async (url, byteLen) => {
      const payload = new Uint8Array(byteLen);
      const t0 = performance.now();
      const resps = await Promise.all([0, 1].map(() =>
        fetch(url, {
          method: 'POST',
          cache: 'no-store',
          body: payload,
          headers: { 'Content-Type': 'application/octet-stream' }
        })
      ));
      for (const r of resps) {
        if (!r.ok) throw new Error('Upload HTTP ' + r.status);
      }
      const elapsedSec = Math.max(0.05, (performance.now() - t0) / 1000);
      return (byteLen * 2 * 8) / (elapsedSec * 1_000_000);
    };

    try {
      return await postStreams('https://speed.cloudflare.com/__up', 1_500_000);
    } catch {
      return await postStreams('/api/net-up', 512 * 1024);
    }
  }

  function pushMonitorSeries(ns) {
    const push = (arr, v) => { arr.push(v); if (arr.length > 24) arr.shift(); };
    push(state.monitor.dlSeries, state.monitor.dlMbps);
    push(state.monitor.ulSeries, state.monitor.ulMbps);
    push(state.monitor.pingSeries, state.monitor.pingMs);
    push(state.monitor.serverCpuSeries, ns?.cpuPct || 0);
  }

  async function pollMonitor(mode = 'telemetry') {
    if (mode === 'full' && state.monitor.testing) return;
    if (mode === 'full') {
      state.monitor.testing = true;
      refreshMonitorChartsIfVisible();
    }
    try {
      const [si, ns] = await Promise.all([
        api('/__desktop/sysinfo'),
        api('/api/net-stats').catch(() => null)
      ]);
      state.monitor.sysinfo = si;
      if (ns) state.monitor.netStats = ns;

      if (mode === 'full') {
        const pj = await measurePingJitter();
        state.monitor.pingMs = pj.pingMs;
        state.monitor.jitterMs = pj.jitterMs;

        state.monitor.dlMbps = await measureDownloadSpeed(4, 6000000, 2048);
        state.monitor.ulMbps = await measureUploadSpeed();
        pushMonitorSeries(ns);
      } else if (mode === 'live1mb') {
        const pj = await measurePingJitter();
        state.monitor.pingMs = pj.pingMs;
        state.monitor.jitterMs = pj.jitterMs;
        state.monitor.dlMbps = await measureDownloadSpeed(1, 1000000, 1024);
        pushMonitorSeries(ns);
      }

      refreshMonitorChartsIfVisible();
    } catch {
      refreshMonitorChartsIfVisible();
    } finally {
      if (mode === 'full') {
        state.monitor.testing = false;
        refreshMonitorChartsIfVisible();
      }
    }
  }

  function startMonitorLoop() {
    stopMonitorLoop();
    pollMonitor('full');
    state.monitor.timer = setInterval(() => {
      if (isMonitorVisible()) {
        pollMonitor(state.monitor.liveProbe ? 'live1mb' : 'telemetry');
      }
    }, 8000);
  }

  function stopMonitorLoop() {
    if (state.monitor.timer) {
      clearInterval(state.monitor.timer);
      state.monitor.timer = null;
    }
  }

  const ASPECT_STORAGE_KEY = 'mf.playerAspect';
  const ASPECT_PRESETS = [
    { id: 'fit', label: 'Gốc', ratio: 0 },
    { id: 'fill', label: 'Tràn viền', ratio: 0 },
    { id: 'stretch', label: 'Kéo đầy', ratio: 0 },
    { id: '16:9', label: '16:9', ratio: 16 / 9 },
    { id: '18:9', label: '18:9', ratio: 18 / 9 },
    { id: '21:9', label: '21:9', ratio: 21 / 9 },
    { id: '4:3', label: '4:3', ratio: 4 / 3 },
    { id: 'free', label: 'Tự do', ratio: 0 }
  ];

  function loadSavedAspectState() {
    const raw = safeJsonParse(localStorage.getItem(ASPECT_STORAGE_KEY) || '{}', {});
    const validIds = ASPECT_PRESETS.map(p => p.id);
    const mode = validIds.includes(raw.mode) ? raw.mode : 'fit';
    const clampScale = (v) => {
      const n = Number(v);
      return Number.isFinite(n) ? Math.min(2.0, Math.max(0.5, Math.round(n * 100) / 100)) : 1.0;
    };
    const ratioW = Math.min(100, Math.max(1, Number(raw.ratioW) || 16));
    const ratioH = Math.min(100, Math.max(1, Number(raw.ratioH) || 9));
    const customRatio = Number.isFinite(Number(raw.customRatio)) && Number(raw.customRatio) > 0 ? Number(raw.customRatio) : 0;
    return {
      mode,
      zoom: clampScale(raw.zoom ?? 1.0),
      scaleX: clampScale(raw.scaleX ?? 1.0),
      scaleY: clampScale(raw.scaleY ?? 1.0),
      ratioW,
      ratioH,
      customRatio
    };
  }

  const playerCtrl = (() => {
    let active = null;

    return {
      isOpen: () => !!active,
      isDrawerOpen: () => !!(active && active.drawerOpen),
      closeDrawer: () => { if (active) active.setDrawer(false); },
      isAspectOpen: () => !!(active && active.aspectOpen),
      closeAspect: () => { if (active) active.setAspectPopover(false); },
      isSubStyleOpen: () => !!(active && active.subStyleOpen),
      closeSubStyle: () => { if (active) active.setSubStylePopover(false); },
      close: () => { if (active) active.close(); },
      togglePlay: () => { if (active) active.togglePlay(); },
      seekBy: (sec) => { if (active) active.seekBy(sec); },
      adjustVolume: (delta) => { if (active) active.adjustVolume(delta); },
      toggleMute: () => { if (active) active.toggleMute(); },
      toggleFullscreen: () => { if (active) active.toggleFullscreen(); },
      nextEp: () => { if (active) active.stepEpisode(1); },
      prevEp: () => { if (active) active.stepEpisode(-1); },
      triggerSkip: () => { if (active) active.triggerSkip(); },
      toggleSubtitle: () => { if (active) active.toggleSubtitle(); },
      cycleSubtitle: () => { if (active) active.cycleSubtitle(); },
      adjustSubDelay: (delta) => { if (active) active.adjustSubDelay(delta); },
      resetSubDelay: () => { if (active) active.resetSubDelay(); },
      _setActive: (inst) => { active = inst; }
    };
  })();

  function openPlayer(movie, servers, initialServerIdx, initialEpisodeIdx) {
    if (playerCtrl.isOpen()) playerCtrl.close();

    const root = document.getElementById('playerRoot');
    let serverIndex = initialServerIdx || 0;
    let episodeIndex = initialEpisodeIdx || 0;
    let hls = null;
    let markers = [];
    let skippedIds = new Set();
    let activeSkip = null;
    let lastSave = -999;
    let drawerOpen = false;
    let drawerFilter = '';
    let aspectPopoverOpen = false;
    let subStylePopoverOpen = false;
    let aspectState = loadSavedAspectState();
    let aspectResizeObserver = null;
    let hudTimer = null;
    let flashTimer = null;
    let draggingScrub = false;
    let wasPlayingBeforeScrub = false;
    let boostVal = 1.0;
    let audioCtx = null;
    let mediaSrc = null;
    let gainNode = null;
    let curSrcIsClean = true;
    let triedServerIndices = new Set([serverIndex]);
    let triedFallbackOnCurrentServer = false;
    let activeStreamToken = 0;
    let activeSubLang = ['vi', 'en', 'off'].includes(state.prefs.defaultSubLang) ? state.prefs.defaultSubLang : 'vi';
    let subDelaySec = 0;
    let useCustomSubOverlay = false;

    const srv0 = servers[serverIndex] || { server_data: [] };
    const ep0 = srv0.server_data[episodeIndex];
    if (!ep0 || !ep0.link_m3u8) { toast('Tập này chưa có luồng HLS'); return; }

    cancelPrefetchMovie();
    document.body.classList.add('player-open');
    syncSeasonalParticles();
    root.innerHTML = `
      <div class="player-overlay" id="playerOverlay">
        <div id="playerStage" class="player-stage">
          <video id="videoEl" autoplay playsinline></video>
          <div id="playerSubOverlay" class="player-sub-overlay hidden"></div>
        </div>

        <div class="player-buffering hidden" id="playerBuffering"></div>
        <div class="player-center-flash" id="playerFlash"></div>

        <div class="player-topbar" id="playerTopbar">
          <div class="player-title-wrap">
            <div class="player-title" id="playerTitleText"></div>
            <div class="player-sub" id="playerSourceLbl">Luồng phát: Tối ưu HD</div>
          </div>
          <div style="display:flex;gap:6px;align-items:center">
            <button class="p-btn" id="btnPlayerDrawer" title="Danh sách tập & máy chủ">${svgIcon('list', 14)}<span>Tập phim</span></button>
            <button class="p-btn" id="btnPlayerClose" title="Đóng trình phát (Esc / Tay cầm B)">${svgIcon('close', 14)}<span>Đóng</span></button>
          </div>
        </div>

        <button id="btnSkipMarker" class="skip-floating hidden"><span>Bỏ qua mở đầu</span>${svgIcon('forward', 14)}</button>

        <div class="player-bottom-hud" id="playerBottomHud">
          <div class="scrubber-wrap" id="scrubberWrap">
            <div class="scrubber-track" id="scrubberTrack">
              <div class="scrubber-buf" id="scrubberBuf" style="width:0%"></div>
              <div class="scrubber-fill" id="scrubberFill" style="width:0%"></div>
              <div class="scrubber-markers" id="scrubberMarkers"></div>
              <div class="scrubber-thumb" id="scrubberThumb" style="left:0%"></div>
            </div>
            <div class="scrubber-tooltip" id="scrubberTooltip">0:00</div>
          </div>

          <div class="player-ctrl-row">
            <div class="player-ctrl-group">
              <button class="p-btn p-btn-icon" id="btnPlayPause" title="Phát / Tạm dừng (Space/K)">${svgIcon('pause', 15)}</button>
              <button class="p-btn" id="btnSeekBack" title="Lùi 10 giây (J / Trái)">${svgIcon('replay10', 14)}<span>10s</span></button>
              <button class="p-btn" id="btnSeekFwd" title="Tiến 10 giây (L / Phải)"><span>10s</span>${svgIcon('forward10', 14)}</button>
              <button class="p-btn p-btn-icon" id="btnPrevEp" title="Tập trước (P / LB)">${svgIcon('prev', 14)}</button>
              <button class="p-btn p-btn-icon" id="btnNextEp" title="Tập sau (N / RB)">${svgIcon('next', 14)}</button>
              <div class="p-vol-wrap">
                <button class="p-btn p-btn-icon" id="btnMute" title="Tắt/Bật tiếng (M)">${svgIcon('vol2', 15)}</button>
                <input type="range" class="p-range" id="volRange" min="0" max="1" step="0.02" value="1" title="Âm lượng" />
                <select class="p-select" id="selPlayerBoost" title="Khuếch đại âm lượng (WebAudio Gain)">
                  <option value="1" selected>100%</option>
                  <option value="1.25">125%</option>
                  <option value="1.5">150%</option>
                  <option value="1.75">175%</option>
                  <option value="2">200%</option>
                </select>
              </div>
              <span class="p-time" id="playerTimeLbl">0:00 / 0:00</span>
            </div>

            <div class="player-ctrl-group">
              <select class="p-select hidden" id="selPlayerSub" style="display:none" title="Ngôn ngữ phụ đề (C / Tay cầm Y)">
                <option value="vi" ${activeSubLang === 'vi' ? 'selected' : ''}>Tiếng Việt</option>
                <option value="en" ${activeSubLang === 'en' ? 'selected' : ''}>English</option>
                <option value="off" ${activeSubLang === 'off' ? 'selected' : ''}>Tắt phụ đề</option>
              </select>
              <div class="p-sub-sync hidden" id="subSyncWrap" style="display:none" title="Đồng bộ phụ đề (-10s đến +10s, phím [ / ])">
                <button class="p-btn p-sub-step" id="btnSubDelayMinus" type="button" title="Lùi phụ đề 0.5 giây ([)">-</button>
                <button class="p-btn p-sub-val" id="btnSubDelayReset" type="button" title="Đặt lại độ trễ phụ đề 0.0s">0.0s</button>
                <button class="p-btn p-sub-step" id="btnSubDelayPlus" type="button" title="Tiến phụ đề 0.5 giây (])">+</button>
              </div>
              <button class="p-btn" id="btnPlayerSubStyle" type="button" aria-expanded="false" aria-controls="playerSubPopover" title="Màu & Font phụ đề">${svgIcon('subtitles', 14)}<span>Aa</span></button>
              <select class="p-select" id="selPlayerQuality" title="Chất lượng HLS">
                <option value="-1" selected>Auto</option>
              </select>
              <select class="p-select" id="selPlayerSpeed" title="Tốc độ phát">
                <option value="0.75">0.75x</option>
                <option value="1" selected>1.0x</option>
                <option value="1.25">1.25x</option>
                <option value="1.5">1.5x</option>
                <option value="2">2.0x</option>
              </select>
              <button class="p-btn" id="btnPlayerAspect" type="button" aria-expanded="false" aria-controls="playerAspectPopover">Tỉ lệ: Gốc</button>
              <button class="p-btn" id="btnFailover">Đổi luồng</button>
              <button class="p-btn p-btn-icon" id="btnPlayerPip" title="Hình trong hình (PiP)">${svgIcon('pip', 15)}</button>
              <button class="p-btn p-btn-icon ${state.desktop.fullscreen ? 'active' : ''}" id="btnPlayerFullscreen" title="Toàn màn hình (F / F11 / Tay cầm X)">${svgIcon(state.desktop.fullscreen ? 'unfullscreen' : 'fullscreen', 15)}</button>
            </div>
          </div>
        </div>

        <div class="player-aspect-popover hidden" id="playerAspectPopover" role="dialog" aria-label="Tuỳ chỉnh tỉ lệ khung hình">
          <div class="aspect-pop-hdr">
            <strong>Tỉ lệ &amp; Khung hình</strong>
            <button type="button" class="p-btn p-btn-icon" id="btnCloseAspectPopover" title="Đóng">${svgIcon('close', 13)}</button>
          </div>
          <div class="aspect-presets-grid" id="aspectPresetsGrid">
            ${ASPECT_PRESETS.map(p => `<button type="button" class="aspect-preset-btn" data-aspect-preset="${p.id}">${esc(p.label)}</button>`).join('')}
          </div>
          ${[
            { key: 'zoom', label: 'Phóng to (Zoom)' },
            { key: 'scaleX', label: 'Kéo ngang (X)' },
            { key: 'scaleY', label: 'Kéo dọc (Y)' }
          ].map(item => `
            <div class="aspect-slider-row">
              <div class="aspect-slider-top">
                <span>${item.label}</span>
                <strong id="aspectVal_${item.key}">100%</strong>
              </div>
              <div class="aspect-slider-ctrl">
                <button type="button" class="aspect-step-btn" data-aspect-step="${item.key}:-0.05">-5%</button>
                <input type="range" class="aspect-range" id="aspectRange_${item.key}" data-aspect-range="${item.key}" min="50" max="200" step="1" value="100" aria-label="${item.label}" />
                <button type="button" class="aspect-step-btn" data-aspect-step="${item.key}:0.05">+5%</button>
              </div>
            </div>
          `).join('')}
          <div class="aspect-custom-row">
            <span style="font-size:11.5px;color:rgba(255,255,255,0.78);margin-right:auto">Tỉ lệ W : H</span>
            <input type="number" class="aspect-num-input" id="aspectRatioW" min="1" max="100" step="0.1" value="${aspectState.ratioW}" aria-label="Tỉ lệ ngang W" />
            <span style="font-weight:700">:</span>
            <input type="number" class="aspect-num-input" id="aspectRatioH" min="1" max="100" step="0.1" value="${aspectState.ratioH}" aria-label="Tỉ lệ dọc H" />
            <button type="button" class="p-btn" id="btnApplyAspectRatio">Áp dụng</button>
          </div>
          <div class="aspect-pop-footer">
            <button type="button" class="p-btn" id="btnResetAspect" style="width:100%">Đặt lại 100%</button>
          </div>
        </div>

        <div class="player-sub-popover hidden" id="playerSubPopover" role="dialog" aria-label="Tuỳ chỉnh phụ đề">
          <div class="aspect-pop-hdr">
            <strong>Kiểu chữ phụ đề</strong>
            <button type="button" class="p-btn p-btn-icon" id="btnCloseSubPopover" title="Đóng">${svgIcon('close', 13)}</button>
          </div>
          <div id="playerSubStyleBody" style="display:flex;flex-direction:column;gap:10px"></div>
        </div>

        <aside class="player-drawer" id="playerDrawer">
          <div class="player-drawer-hdr">
            <strong>Danh sách tập & Máy chủ</strong>
            <button class="p-btn p-btn-icon" id="btnCloseDrawer">${svgIcon('close', 14)}</button>
          </div>
          <div class="player-drawer-body">
            <div class="chips-row" id="drawerServerChips"></div>
            <input id="drawerEpSearch" class="ep-search-input" style="width:100%;margin-bottom:10px" placeholder="Tìm tập nhanh..." />
            <div class="drawer-ep-list" id="drawerEpList"></div>
          </div>
        </aside>
      </div>`;

    const overlay = document.getElementById('playerOverlay');
    const stage = document.getElementById('playerStage');
    const video = document.getElementById('videoEl');
    const bufferingEl = document.getElementById('playerBuffering');
    const flashEl = document.getElementById('playerFlash');
    const skipBtn = document.getElementById('btnSkipMarker');
    const scrubWrap = document.getElementById('scrubberWrap');
    const scrubBuf = document.getElementById('scrubberBuf');
    const scrubFill = document.getElementById('scrubberFill');
    const scrubThumb = document.getElementById('scrubberThumb');
    const scrubMarkers = document.getElementById('scrubberMarkers');
    const scrubTip = document.getElementById('scrubberTooltip');
    const timeLbl = document.getElementById('playerTimeLbl');
    const btnPlayPause = document.getElementById('btnPlayPause');
    const btnMute = document.getElementById('btnMute');
    const volRange = document.getElementById('volRange');
    const selBoost = document.getElementById('selPlayerBoost');
    const selQuality = document.getElementById('selPlayerQuality');
    const selSpeed = document.getElementById('selPlayerSpeed');
    const drawerEl = document.getElementById('playerDrawer');

    function currentSrv() {
      return servers[serverIndex] || { server_data: [] };
    }
    function currentEp() {
      return currentSrv().server_data[episodeIndex];
    }

    function showFlash(iconName, text) {
      flashEl.innerHTML = `${iconName ? svgIcon(iconName, 16) : ''}<span>${esc(text)}</span>`;
      flashEl.classList.add('show');
      clearTimeout(flashTimer);
      flashTimer = setTimeout(() => flashEl.classList.remove('show'), 750);
    }

    function wakeHud() {
      overlay.classList.remove('hud-hidden');
      clearTimeout(hudTimer);
      if (!video.paused && !drawerOpen && !aspectPopoverOpen && !subStylePopoverOpen && !draggingScrub) {
        hudTimer = setTimeout(() => {
          if (!video.paused && !drawerOpen && !aspectPopoverOpen && !subStylePopoverOpen && !draggingScrub) {
            overlay.classList.add('hud-hidden');
          }
        }, 3000);
      }
    }

    function updatePlayPauseUi() {
      btnPlayPause.innerHTML = svgIcon(video.paused ? 'play' : 'pause', 15);
      wakeHud();
    }

    function updateMuteUi() {
      const muted = video.muted || video.volume === 0;
      btnMute.innerHTML = svgIcon(muted ? 'volX' : 'vol2', 15);
      volRange.value = video.muted ? '0' : String(video.volume);
    }

    function ensureGainBoost(val) {
      boostVal = val;
      if (val <= 1.0 && !gainNode) return;
      try {
        if (!audioCtx) {
          const AC = window.AudioContext || window.webkitAudioContext;
          if (!AC) return;
          audioCtx = new AC();
          mediaSrc = audioCtx.createMediaElementSource(video);
          gainNode = audioCtx.createGain();
          mediaSrc.connect(gainNode);
          gainNode.connect(audioCtx.destination);
        }
        if (audioCtx.state === 'suspended') audioCtx.resume().catch(() => {});
        if (gainNode) gainNode.gain.value = val;
      } catch {
        toast('Không thể kích hoạt khuếch đại âm thanh trên luồng này');
      }
    }

    let scrubTargetSec = 0;
    let scrubCommitLockUntil = 0;
    let lastLiveScrubAt = 0;
    let scrubMoveRaf = 0;
    let scrubPointerX = 0;

    function isTimeBuffered(sec) {
      const buffered = video.buffered;
      for (let i = 0; i < buffered.length; i++) {
        if (sec >= buffered.start(i) - 0.05 && sec <= buffered.end(i) + 0.05) return true;
      }
      return false;
    }

    function renderScrubberMarkers() {
      const dur = video.duration || 0;
      if (!dur || !markers.length) {
        scrubMarkers.innerHTML = '';
        return;
      }
      scrubMarkers.style.pointerEvents = 'none';
      scrubMarkers.innerHTML = markers.map(m => {
        const start = Math.max(0, Math.min(dur, m.start || 0));
        const end = m.openEnd && dur > start ? dur : Math.max(start, Math.min(dur, m.end || start + 2));
        const leftPct = (start / dur) * 100;
        const widthPct = Math.max(0.4, ((end - start) / dur) * 100);
        const cls = m.type === 'ad' ? 'marker-ad' : (m.type === 'outro' ? 'marker-outro' : 'marker-intro');
        const label = m.label || (m.type === 'ad' ? 'Quảng cáo' : m.type === 'outro' ? 'Outro' : 'Intro');
        return `<span class="scrubber-marker ${cls}" style="left:${leftPct.toFixed(3)}%;width:${widthPct.toFixed(3)}%;pointer-events:none"></span>`;
      }).join('');
    }

    function syncScrubberUi() {
      const dur = video.duration || 0;
      const rawCur = video.currentTime || 0;
      const locked = draggingScrub || (Date.now() < scrubCommitLockUntil && (video.seeking || Math.abs(rawCur - scrubTargetSec) > 1.5));
      if (!locked) scrubCommitLockUntil = 0;
      const cur = locked ? scrubTargetSec : rawCur;
      const pct = dur > 0 ? Math.min(100, Math.max(0, (cur / dur) * 100)) : 0;
      scrubFill.style.width = `${pct}%`;
      scrubThumb.style.left = `${pct}%`;
      const timeText = `${formatTime(cur)} / ${formatTime(dur)}`;
      if (timeLbl.textContent !== timeText) timeLbl.textContent = timeText;

      const buffered = video.buffered;
      let bufEnd = 0;
      if (dur > 0) {
        for (let i = 0; i < buffered.length; i++) {
          if (buffered.start(i) <= rawCur + 1) bufEnd = Math.max(bufEnd, buffered.end(i));
        }
      }
      scrubBuf.style.width = dur > 0 ? `${Math.min(100, (bufEnd / dur) * 100)}%` : '0%';
    }

    function renderDrawer() {
      const srvChips = document.getElementById('drawerServerChips');
      const epListEl = document.getElementById('drawerEpList');
      srvChips.innerHTML = servers.map((s, i) => `
        <button class="chip ${i === serverIndex ? 'active' : ''}" data-drawer-srv="${i}">${esc(formatServerLabel(s.server_name, i))}</button>
      `).join('');
      const list = currentSrv().server_data || [];
      const q = drawerFilter.trim().toLowerCase();
      const filtered = list
        .map((ep, idx) => ({ ep, idx }))
        .filter(({ ep }) => !q || String(ep.name || '').toLowerCase().includes(q));
      epListEl.innerHTML = filtered.map(({ ep, idx }) => {
        const pct = getEpisodeProgressPct(movie.slug, idx);
        return `
          <button class="ep-btn ${idx === episodeIndex ? 'active' : ''} ${pct >= 85 ? 'watched' : ''}" data-drawer-ep="${idx}">
            <span>${esc(ep.name)}</span>
            ${pct > 0 ? `<span class="ep-btn-bar"><span style="width:${pct}%"></span></span>` : ''}
          </button>`;
      }).join('');

      srvChips.querySelectorAll('[data-drawer-srv]').forEach(btn => {
        btn.onclick = () => {
          const nextSrv = parseInt(btn.dataset.drawerSrv, 10) || 0;
          if (nextSrv === serverIndex) return;
          saveCurrentProgress(true);
          serverIndex = nextSrv;
          const maxIdx = Math.max(0, (currentSrv().server_data || []).length - 1);
          if (episodeIndex > maxIdx) episodeIndex = maxIdx;
          loadCurrentEpisode(false, true);
        };
      });
      epListEl.querySelectorAll('[data-drawer-ep]').forEach(btn => {
        btn.onclick = () => {
          const nextEp = parseInt(btn.dataset.drawerEp, 10) || 0;
          if (nextEp === episodeIndex) return;
          saveCurrentProgress(true);
          episodeIndex = nextEp;
          loadCurrentEpisode(true, true);
        };
      });
    }

    function setDrawer(open) {
      drawerOpen = !!open;
      drawerEl.classList.toggle('open', drawerOpen);
      document.getElementById('btnPlayerDrawer').classList.toggle('active', drawerOpen);
      if (drawerOpen) renderDrawer();
      wakeHud();
    }

    function populateQualitySelector() {
      if (!hls || !hls.levels || !hls.levels.length) {
        selQuality.innerHTML = '<option value="-1" selected>Auto</option>';
        return;
      }
      const opts = ['<option value="-1" selected>Auto</option>'];
      const indexed = hls.levels.map((lvl, i) => ({
        idx: i,
        height: lvl.height || 0,
        bitrate: lvl.bitrate || 0
      })).sort((a, b) => (b.height - a.height) || (b.bitrate - a.bitrate));
      for (const item of indexed) {
        const lbl = item.height ? `${item.height}p` : `${Math.round(item.bitrate / 1000)}kbps`;
        opts.push(`<option value="${item.idx}">${esc(lbl)}</option>`);
      }
      selQuality.innerHTML = opts.join('');
    }

    const subOverlayEl = document.getElementById('playerSubOverlay');
    const selSubEl = document.getElementById('selPlayerSub');
    const subSyncWrapEl = document.getElementById('subSyncWrap');
    const btnSubMinus = document.getElementById('btnSubDelayMinus');
    const btnSubReset = document.getElementById('btnSubDelayReset');
    const btnSubPlus = document.getElementById('btnSubDelayPlus');

    function subLangDisplayName(code) {
      if (code === 'en') return 'English';
      if (code === 'off') return 'Tắt phụ đề';
      return 'Tiếng Việt';
    }

    function classifySubTrack(langRaw, nameRaw) {
      const combined = `${langRaw || ''} ${nameRaw || ''}`.toLowerCase();
      if (/\b(en|eng|english)\b/.test(combined)) return 'en';
      if (/\b(vi|vie|viet)\b|tiếng\s*việt|tieng\s*viet/.test(combined)) return 'vi';
      return '';
    }

    function hasEngSubAvailable() {
      const hTracks = (hls && Array.isArray(hls.subtitleTracks)) ? hls.subtitleTracks : [];
      if (hTracks.some(t => classifySubTrack(t.lang, t.name) === 'en')) return true;
      let nativeCount = 0;
      let nativeAllVi = true;
      if (video && video.textTracks) {
        for (let i = 0; i < video.textTracks.length; i++) {
          const tt = video.textTracks[i];
          if (tt.kind !== 'subtitles' && tt.kind !== 'captions') continue;
          nativeCount++;
          const cls = classifySubTrack(tt.language, tt.label);
          if (cls === 'en') return true;
          if (cls !== 'vi') nativeAllVi = false;
        }
      }
      const hlsAllVi = hTracks.length > 0 && hTracks.every(t => classifySubTrack(t.lang, t.name) === 'vi');
      if ((hTracks.length > 0 && hlsAllVi && nativeCount === 0) || (hTracks.length === 0 && nativeCount > 0 && nativeAllVi)) {
        return false;
      }
      if (movie && Array.isArray(movie.sub_langs) && movie.sub_langs.some(s => /^en/i.test(String(s || ''))) && (hTracks.length > 0 || nativeCount > 0)) {
        return true;
      }
      return false;
    }

    function applySubControlsVisibility(show) {
      if (selSubEl) {
        selSubEl.classList.toggle('hidden', !show);
        selSubEl.style.display = show ? '' : 'none';
      }
      if (subSyncWrapEl) {
        subSyncWrapEl.classList.toggle('hidden', !show);
        subSyncWrapEl.style.display = show ? '' : 'none';
      }
    }

    function shiftCuesInTrack(tt, delaySec) {
      if (!tt || !tt.cues) return true;
      let writable = true;
      for (let i = 0; i < tt.cues.length; i++) {
        const cue = tt.cues[i];
        if (cue._mfOrigStart === undefined) {
          cue._mfOrigStart = cue.startTime;
          cue._mfOrigEnd = cue.endTime;
        }
        if (cue._mfAppliedDelay === delaySec) continue;
        const rawStart = cue._mfOrigStart + delaySec;
        const rawEnd = cue._mfOrigEnd + delaySec;
        const newStart = rawEnd <= 0 ? 0 : Math.max(0, rawStart);
        const newEnd = rawEnd <= 0 ? 0 : Math.max(newStart, rawEnd);
        try {
          if (newStart > cue.endTime) {
            cue.endTime = newEnd;
            cue.startTime = newStart;
          } else {
            cue.startTime = newStart;
            cue.endTime = newEnd;
          }
          cue._mfAppliedDelay = delaySec;
        } catch {
          writable = false;
        }
      }
      return writable;
    }

    function renderFallbackSubCue() {
      if (!subOverlayEl) return;
      if (!useCustomSubOverlay || activeSubLang === 'off' || !video || !video.textTracks) {
        subOverlayEl.classList.add('hidden');
        subOverlayEl.innerHTML = '';
        return;
      }
      const targetTime = (video.currentTime || 0) - subDelaySec;
      const lines = [];
      for (let i = 0; i < video.textTracks.length; i++) {
        const tt = video.textTracks[i];
        if (!tt._mfSelected || !tt.cues) continue;
        for (let j = 0; j < tt.cues.length; j++) {
          const cue = tt.cues[j];
          const s = cue._mfOrigStart !== undefined ? cue._mfOrigStart : cue.startTime;
          const e = cue._mfOrigEnd !== undefined ? cue._mfOrigEnd : cue.endTime;
          if (targetTime >= s && targetTime <= e && cue.text) {
            lines.push(String(cue.text).replace(/<[^>]+>/g, '').trim());
          }
        }
      }
      if (lines.length) {
        subOverlayEl.innerHTML = `<span class="player-sub-line">${esc(lines.join('\n'))}</span>`;
        subOverlayEl.classList.remove('hidden');
      } else {
        subOverlayEl.classList.add('hidden');
        subOverlayEl.innerHTML = '';
      }
    }

    function syncSubtitleState() {
      const hasEngSub = hasEngSubAvailable();
      applySubControlsVisibility(hasEngSub);
      if (selSubEl && selSubEl.value !== activeSubLang) {
        selSubEl.value = activeSubLang;
      }
      if (btnSubReset) {
        const sign = subDelaySec > 0 ? '+' : '';
        btnSubReset.textContent = `${sign}${subDelaySec.toFixed(1)}s`;
      }

      if (hls) {
        const tracks = hls.subtitleTracks || [];
        if (activeSubLang === 'off') {
          hls.subtitleTrack = -1;
          hls.subtitleDisplay = false;
        } else if (tracks.length > 0) {
          let idx = tracks.findIndex(t => classifySubTrack(t.lang, t.name) === activeSubLang);
          if (idx < 0 && activeSubLang === 'vi') {
            idx = tracks.findIndex(t => classifySubTrack(t.lang, t.name) !== 'en');
          }
          hls.subtitleDisplay = idx >= 0;
          hls.subtitleTrack = idx;
        }
      }

      useCustomSubOverlay = false;
      if (video && video.textTracks) {
        let matchedIdx = -1;
        if (activeSubLang !== 'off') {
          if (hls && hls.subtitleTrack >= 0 && hls.subtitleTracks && hls.subtitleTracks[hls.subtitleTrack]) {
            const trk = hls.subtitleTracks[hls.subtitleTrack];
            const hLang = String(trk.lang || '').toLowerCase();
            const hName = String(trk.name || '').toLowerCase();
            for (let i = 0; i < video.textTracks.length; i++) {
              const tt = video.textTracks[i];
              if (tt.kind !== 'subtitles' && tt.kind !== 'captions') continue;
              const tL = String(tt.language || '').toLowerCase();
              const tN = String(tt.label || '').toLowerCase();
              if ((tL && hLang && (tL === hLang || tL.startsWith(hLang.slice(0, 2)))) || (tN && hName && tN === hName)) {
                matchedIdx = i;
                break;
              }
            }
          }
          if (matchedIdx < 0) {
            for (let i = 0; i < video.textTracks.length; i++) {
              const tt = video.textTracks[i];
              if (tt.kind !== 'subtitles' && tt.kind !== 'captions') continue;
              if (classifySubTrack(tt.language, tt.label) === activeSubLang) {
                matchedIdx = i;
                break;
              }
            }
          }
          if (matchedIdx < 0 && activeSubLang === 'vi' && video.textTracks.length === 1) {
            const only = video.textTracks[0];
            if ((only.kind === 'subtitles' || only.kind === 'captions') && classifySubTrack(only.language, only.label) !== 'en') {
              matchedIdx = 0;
            }
          }
        }

        for (let i = 0; i < video.textTracks.length; i++) {
          const tt = video.textTracks[i];
          if (tt.kind !== 'subtitles' && tt.kind !== 'captions') continue;
          const isTarget = (i === matchedIdx && activeSubLang !== 'off');
          tt._mfSelected = isTarget;
          if (!isTarget) {
            tt.mode = 'disabled';
          } else {
            const writable = shiftCuesInTrack(tt, subDelaySec);
            if (!writable && subDelaySec !== 0) {
              useCustomSubOverlay = true;
              tt.mode = 'hidden';
            } else {
              tt.mode = 'showing';
            }
          }
        }
      }
      renderFallbackSubCue();
    }

    function setSubtitleLanguage(nextLang, withToast = false) {
      activeSubLang = ['vi', 'en', 'off'].includes(nextLang) ? nextLang : 'vi';
      state.prefs.defaultSubLang = activeSubLang;
      savePrefs();
      syncSubtitleState();
      const lbl = subLangDisplayName(activeSubLang);
      showFlash('subtitles', lbl);
      if (withToast) toast(`Phụ đề: ${lbl}`);
      wakeHud();
    }

    let lastCaption = 'vi';
    function toggleSubtitle() {
      if (!hasEngSubAvailable()) return;
      if (activeSubLang !== 'off') lastCaption = activeSubLang;
      setSubtitleLanguage(activeSubLang === 'off' ? lastCaption : 'off', true);
    }
    function cycleSubtitle() {
      if (!hasEngSubAvailable()) return;
      const order = ['vi', 'en', 'off'];
      const next = order[(order.indexOf(activeSubLang) + 1) % order.length];
      setSubtitleLanguage(next, true);
    }

    function setSubtitleDelay(nextDelay, announce = true) {
      if (!hasEngSubAvailable()) return;
      const clamped = Math.max(-10, Math.min(10, Math.round(nextDelay * 10) / 10));
      subDelaySec = Object.is(clamped, -0) ? 0 : clamped;
      syncSubtitleState();
      if (announce) {
        const sign = subDelaySec > 0 ? '+' : '';
        showFlash('subtitles', `Độ trễ phụ đề: ${sign}${subDelaySec.toFixed(1)}s`);
      }
      wakeHud();
    }

    function findNextAvailableServer(curSrvIdx) {
      if (!Array.isArray(servers) || servers.length <= 1) return -1;
      for (let offset = 1; offset < servers.length; offset++) {
        const idx = (curSrvIdx + offset) % servers.length;
        if (triedServerIndices.has(idx)) continue;
        const list = (servers[idx] && servers[idx].server_data) || [];
        if (list.some(item => item && item.link_m3u8)) return idx;
      }
      return -1;
    }

    function matchEpisodeIndexForServer(targetSrvIdx, refEp, fallbackIdx) {
      const list = (servers[targetSrvIdx] && servers[targetSrvIdx].server_data) || [];
      if (!list.length) return 0;
      if (refEp) {
        if (refEp.slug) {
          const bySlug = list.findIndex(item => item && item.slug === refEp.slug && item.link_m3u8);
          if (bySlug >= 0) return bySlug;
        }
        const refName = String(refEp.name || '').trim().toLowerCase();
        if (refName) {
          const byName = list.findIndex(item => item && String(item.name || '').trim().toLowerCase() === refName && item.link_m3u8);
          if (byName >= 0) return byName;
        }
        const refDigits = String(refEp.slug || refEp.name || '').replace(/\D+/g, '');
        if (refDigits) {
          const byDigits = list.findIndex(item => item && String(item.slug || item.name || '').replace(/\D+/g, '') === refDigits && item.link_m3u8);
          if (byDigits >= 0) return byDigits;
        }
      }
      const clamped = Math.min(Math.max(0, fallbackIdx || 0), list.length - 1);
      if (list[clamped] && list[clamped].link_m3u8) return clamped;
      const firstValid = list.findIndex(item => item && item.link_m3u8);
      return firstValid >= 0 ? firstValid : 0;
    }

    function isManagedStreamUrl(rawUrl) {
      return rawUrl.includes('/api/hls-master/') ||
        rawUrl.includes('/api/ani-master/') ||
        rawUrl.includes('/api/hls-src/') ||
        rawUrl.includes('/api/clean-m3u8');
    }

    function appendStreamQueryParams(rawUrl, subLang, withAp) {
      const hashIdx = rawUrl.indexOf('#');
      const base = hashIdx >= 0 ? rawUrl.slice(0, hashIdx) : rawUrl;
      const hash = hashIdx >= 0 ? rawUrl.slice(hashIdx) : '';
      const qIdx = base.indexOf('?');
      const pathPart = qIdx >= 0 ? base.slice(0, qIdx) : base;
      const queryPart = qIdx >= 0 ? base.slice(qIdx + 1) : '';
      const params = new URLSearchParams(queryPart);
      params.set('sub', subLang || 'vi');
      if (withAp) params.set('ap', '1');
      const qs = params.toString();
      return (qs ? `${pathPart}?${qs}` : pathPart) + hash;
    }

    function resolveStreamUrl(rawUrl, subLang, withAp = false) {
      if (isManagedStreamUrl(rawUrl)) {
        return appendStreamQueryParams(rawUrl, subLang, withAp);
      }
      return `/api/clean-m3u8?url=${encodeURIComponent(rawUrl)}&sub=${encodeURIComponent(subLang)}${withAp ? '&ap=1' : ''}`;
    }

    function handleStreamFailure(srcUrl, rawUrl, resumeSec) {
      const hasVirtualHash = rawUrl.includes('#');
      const isManaged = isManagedStreamUrl(rawUrl);
      const fbUrl = (hasVirtualHash || isManaged)
        ? resolveStreamUrl(rawUrl, activeSubLang, true)
        : rawUrl;
      if (!triedFallbackOnCurrentServer && srcUrl !== fbUrl) {
        triedFallbackOnCurrentServer = true;
        curSrcIsClean = hasVirtualHash || isManaged;
        attachStream(fbUrl, (hasVirtualHash || isManaged) ? 'Dự phòng (Relay)' : 'Dự phòng (Trực tiếp)', rawUrl, resumeSec);
        return;
      }
      triedFallbackOnCurrentServer = true;

      const nextSrvIdx = findNextAvailableServer(serverIndex);
      if (nextSrvIdx >= 0) {
        const refEp = currentEp();
        const curPos = (video && Number.isFinite(video.currentTime) && video.currentTime > 3)
          ? video.currentTime
          : (resumeSec || 0);
        triedServerIndices.add(nextSrvIdx);
        serverIndex = nextSrvIdx;
        episodeIndex = matchEpisodeIndexForServer(nextSrvIdx, refEp, episodeIndex);
        triedFallbackOnCurrentServer = false;
        toast('Đang tự động chuyển sang máy chủ dự phòng...');
        loadCurrentEpisode(true, false, curPos);
        return;
      }
      toast('Không thể phát luồng từ các máy chủ hiện có');
    }

    async function attachStream(srcUrl, label, rawUrl, resumeSec) {
      const streamToken = ++activeStreamToken;
      document.getElementById('playerSourceLbl').textContent = `Luồng phát: ${label}`;
      if (hls) { hls.destroy(); hls = null; }
      video.onerror = null;
      video.onloadedmetadata = null;
      applySubControlsVisibility(false);
      selQuality.innerHTML = '<option value="-1" selected>Auto</option>';
      let soughtResume = false;
      const tryResume = () => {
        if (!soughtResume && resumeSec > 5 && Number.isFinite(video.duration) && resumeSec < video.duration - 10) {
          soughtResume = true;
          video.currentTime = resumeSec;
        }
      };

      const isHttpOrigin = window.location.protocol === 'http:' || window.location.protocol === 'https:';

      const Hls = await loadHlsScript();
      if (streamToken !== activeStreamToken) return;
      if (Hls && Hls.isSupported()) {
        const localHls = new Hls({
          enableWorker: isHttpOrigin,
          startFragPrefetch: true,
          subtitleDisplay: true,
          maxBufferLength: 45,
          backBufferLength: 60
        });
        hls = localHls;
        localHls.loadSource(srcUrl);
        localHls.attachMedia(video);
        localHls.on(Hls.Events.MANIFEST_PARSED, () => {
          if (streamToken !== activeStreamToken) return;
          populateQualitySelector();
          video.playbackRate = parseFloat(selSpeed.value) || 1;
          video.play().catch(() => {});
          tryResume();
          syncSubtitleState();
        });
        localHls.on(Hls.Events.SUBTITLE_TRACKS_UPDATED, () => {
          if (streamToken !== activeStreamToken) return;
          syncSubtitleState();
        });
        if (Hls.Events.SUBTITLE_FRAG_PROCESSED) {
          localHls.on(Hls.Events.SUBTITLE_FRAG_PROCESSED, () => {
            if (streamToken !== activeStreamToken) return;
            syncSubtitleState();
          });
        }
        localHls.on(Hls.Events.ERROR, (_, data) => {
          if (streamToken !== activeStreamToken) return;
          if (data.fatal) {
            handleStreamFailure(srcUrl, rawUrl, resumeSec);
          }
        });
      } else {
        video.src = srcUrl;
        video.onloadedmetadata = () => {
          if (streamToken !== activeStreamToken) return;
          video.playbackRate = parseFloat(selSpeed.value) || 1;
          tryResume();
          renderScrubberMarkers();
          syncSubtitleState();
          video.play().catch(() => {});
        };
        video.onerror = () => {
          if (streamToken !== activeStreamToken) return;
          handleStreamFailure(srcUrl, rawUrl, resumeSec);
        };
      }

      if (video && video.textTracks && !video.textTracks._mfBound) {
        video.textTracks._mfBound = true;
        video.textTracks.addEventListener('addtrack', () => syncSubtitleState());
        video.textTracks.addEventListener('change', () => renderFallbackSubCue());
      }
    }

    function saveCurrentProgress(force = false) {
      const ep = currentEp();
      if (!ep) return;
      const t = video.currentTime || 0;
      const dur = video.duration || 0;
      if (!force && (t <= 5 || Math.abs(t - lastSave) < 12)) return;
      if (t <= 1) return;
      lastSave = t;
      recordEpisodeProgress(movie.slug, episodeIndex, t, dur);
      const entry = {
        slug: movie.slug,
        name: movie.name,
        poster: movie.poster_url || movie.thumb_url,
        episodeIndex,
        episodeName: ep.name,
        currentTime: t,
        duration: dur
      };
      state.history = [entry, ...state.history.filter(x => x.slug !== movie.slug)].slice(0, 40);
      localStorage.setItem('mf.history', JSON.stringify(state.history));
      if (state.token) {
        api('/api/user/history', { method: 'POST', json: entry }).catch(() => {});
      }
    }

    function loadCurrentEpisode(useSavedResume, resetFailover = true, overrideResumeSec = null) {
      if (resetFailover) {
        triedServerIndices = new Set([serverIndex]);
      } else {
        triedServerIndices.add(serverIndex);
      }
      triedFallbackOnCurrentServer = false;

      const srv = currentSrv();
      const ep = currentEp();
      if (!ep || !ep.link_m3u8) { toast('Tập này chưa có luồng HLS'); return; }

      markers = [];
      skippedIds = new Set();
      activeSkip = null;
      lastSave = -999;
      curSrcIsClean = true;
      skipBtn.classList.add('hidden');
      scrubMarkers.innerHTML = '';

      document.getElementById('playerTitleText').textContent = `${getDisplayTitles(movie).primary || movie.name} — ${ep.name}`;
      document.getElementById('btnPrevEp').disabled = episodeIndex <= 0;
      document.getElementById('btnNextEp').disabled = episodeIndex + 1 >= srv.server_data.length;

      let resumeSec = 0;
      if (typeof overrideResumeSec === 'number' && Number.isFinite(overrideResumeSec) && overrideResumeSec > 3) {
        resumeSec = overrideResumeSec;
      } else if (useSavedResume) {
        const epRec = state.epProgress[movie.slug]?.[String(episodeIndex)];
        const hist = state.history.find(h => h.slug === movie.slug && h.episodeIndex === episodeIndex);
        if (epRec && epRec.t > 5 && (!epRec.d || epRec.t < epRec.d - 15)) resumeSec = epRec.t;
        else if (hist && hist.currentTime > 5 && (!hist.duration || hist.currentTime < hist.duration - 15)) resumeSec = hist.currentTime;
      }

      const rawUrl = ep.link_m3u8.trim();
      const cleanUrl = resolveStreamUrl(rawUrl, activeSubLang, false);
      attachStream(cleanUrl, 'Tối ưu HD', rawUrl, resumeSec);

      const epDigits = (ep.slug || String(episodeIndex + 1)).replace(/\D+/g, '') || '1';
      const titleHint = movie.origin_name || movie.name || '';
      api(`/api/ads/${encodeURIComponent(movie.slug)}/${encodeURIComponent(epDigits)}?title=${encodeURIComponent(titleHint)}`)
        .then(r => {
          markers = r.markers || [];
          renderScrubberMarkers();
          evaluatePlaybackMarkers(false);
        })
        .catch(() => {});

      if (drawerOpen) renderDrawer();
      wakeHud();
    }

    function stepEpisode(delta) {
      const srv = currentSrv();
      const next = episodeIndex + delta;
      if (next < 0 || next >= srv.server_data.length) return;
      saveCurrentProgress(true);
      episodeIndex = next;
      loadCurrentEpisode(true);
      showFlash(delta > 0 ? 'next' : 'prev', currentEp()?.name || '');
    }

    function togglePlay() {
      if (video.paused) {
        video.play().catch(() => {});
        showFlash('play', 'Phát');
      } else {
        video.pause();
        showFlash('pause', 'Tạm dừng');
      }
      updatePlayPauseUi();
    }

    function seekBy(deltaSec) {
      const dur = video.duration || 0;
      const next = Math.max(0, Math.min(dur > 0 ? dur : Infinity, (video.currentTime || 0) + deltaSec));
      video.currentTime = next;
      syncScrubberUi();
      showFlash(deltaSec >= 0 ? 'forward10' : 'replay10', (deltaSec >= 0 ? '+' : '') + deltaSec + 's');
      wakeHud();
    }

    function adjustVolume(delta) {
      video.muted = false;
      video.volume = Math.max(0, Math.min(1, (video.volume || 0) + delta));
      updateMuteUi();
      showFlash(video.volume === 0 ? 'volX' : 'vol2', `${Math.round(video.volume * 100)}%`);
      wakeHud();
    }

    function toggleMute() {
      video.muted = !video.muted;
      updateMuteUi();
      showFlash(video.muted ? 'volX' : 'vol2', video.muted ? 'Tắt tiếng' : `${Math.round(video.volume * 100)}%`);
      wakeHud();
    }

    let programmaticSkipUntil = 0;
    function getMarkerKey(m, endSec) {
      return (m && m.id) ? String(m.id) : `${(m && m.type) || 'skip'}_${m ? m.start : 0}_${endSec}`;
    }

    function triggerSkip() {
      if (!activeSkip) return;
      skippedIds.add(activeSkip.mkId);
      programmaticSkipUntil = Date.now() + 900;
      video.currentTime = activeSkip.end + 0.1;
      skipBtn.classList.add('hidden');
      activeSkip = null;
      showFlash('forward', 'Đã bỏ qua');
    }

    let onWindowPointerMove = null;
    let onWindowPointerUp = null;
    let onAspectStageResize = null;

    function closePlayer() {
      activeStreamToken++;
      saveCurrentProgress(true);
      clearTimeout(hudTimer);
      clearTimeout(flashTimer);
      cancelAnimationFrame(scrubMoveRaf);
      if (aspectResizeObserver) { aspectResizeObserver.disconnect(); aspectResizeObserver = null; }
      if (onAspectStageResize) window.removeEventListener('resize', onAspectStageResize);
      if (onWindowPointerMove) window.removeEventListener('pointermove', onWindowPointerMove);
      if (onWindowPointerUp) {
        window.removeEventListener('pointerup', onWindowPointerUp);
        window.removeEventListener('pointercancel', onWindowPointerUp);
      }
      if (hls) { hls.destroy(); hls = null; }
      video.onerror = null;
      video.onloadedmetadata = null;
      video.ontimeupdate = null;
      video.pause();
      video.removeAttribute('src');
      video.load();
      if (document.pictureInPictureElement === video) {
        document.exitPictureInPicture().catch(() => {});
      }
      if (audioCtx) { audioCtx.close().catch(() => {}); audioCtx = null; }
      playerCtrl._setActive(null);
      root.innerHTML = '';
      document.body.classList.remove('player-open');
      syncSeasonalParticles();
      if (state.detailSlug) render();
    }

    // Event wiring
    overlay.addEventListener('mousemove', wakeHud);
    const topbarEl = document.getElementById('playerTopbar');
    const bottomHudEl = document.getElementById('playerBottomHud');
    const aspectPopEl = document.getElementById('playerAspectPopover');
    const subPopEl = document.getElementById('playerSubPopover');
    const subPopBodyEl = document.getElementById('playerSubStyleBody');
    const btnSubStyle = document.getElementById('btnPlayerSubStyle');
    const btnAspect = document.getElementById('btnPlayerAspect');
    [topbarEl, bottomHudEl, aspectPopEl, subPopEl].forEach(el => {
      if (!el) return;
      el.addEventListener('click', (e) => e.stopPropagation());
      el.addEventListener('dblclick', (e) => e.stopPropagation());
    });
    stage.addEventListener('click', () => {
      if (subStylePopoverOpen) { setSubStylePopover(false); return; }
      if (aspectPopoverOpen) { setAspectPopover(false); return; }
      if (drawerOpen) { setDrawer(false); return; }
      togglePlay();
    });
    stage.addEventListener('dblclick', () => windowOp('fullscreen'));

    btnPlayPause.onclick = (e) => { e.stopPropagation(); togglePlay(); };
    document.getElementById('btnSeekBack').onclick = () => seekBy(-10);
    document.getElementById('btnSeekFwd').onclick = () => seekBy(10);
    document.getElementById('btnPrevEp').onclick = () => stepEpisode(-1);
    document.getElementById('btnNextEp').onclick = () => stepEpisode(1);
    btnMute.onclick = toggleMute;
    volRange.oninput = () => {
      video.muted = false;
      video.volume = parseFloat(volRange.value) || 0;
      updateMuteUi();
      wakeHud();
    };
    selBoost.onchange = () => {
      const val = parseFloat(selBoost.value) || 1.0;
      ensureGainBoost(val);
      showFlash('vol2', `Âm lượng ${Math.round(val * 100)}%`);
      wakeHud();
    };
    if (selSubEl) {
      selSubEl.onchange = () => {
        setSubtitleLanguage(selSubEl.value, false);
      };
    }
    if (btnSubMinus) btnSubMinus.onclick = () => setSubtitleDelay(subDelaySec - 0.5, true);
    if (btnSubReset) btnSubReset.onclick = () => setSubtitleDelay(0, true);
    if (btnSubPlus) btnSubPlus.onclick = () => setSubtitleDelay(subDelaySec + 0.5, true);
    selQuality.onchange = () => {
      if (!hls) return;
      hls.currentLevel = parseInt(selQuality.value, 10);
      const lbl = selQuality.options[selQuality.selectedIndex]?.textContent || 'Auto';
      showFlash(null, `Chất lượng: ${lbl}`);
      wakeHud();
    };
    selSpeed.onchange = () => {
      const rate = parseFloat(selSpeed.value) || 1;
      video.playbackRate = rate;
      showFlash(null, `${rate}x`);
      wakeHud();
    };

    function clampAspectScale(v) {
      const n = Number(v);
      return Number.isFinite(n) ? Math.min(2.0, Math.max(0.5, Math.round(n * 100) / 100)) : 1.0;
    }

    function applyAspectTransform(persist = true) {
      if (persist) {
        localStorage.setItem(ASPECT_STORAGE_KEY, JSON.stringify(aspectState));
      }
      const preset = ASPECT_PRESETS.find(p => p.id === aspectState.mode) || ASPECT_PRESETS[0];
      const targetRatio = aspectState.mode === 'free' ? (aspectState.customRatio || 0) : (preset.ratio || 0);

      if (aspectState.mode === 'fill') {
        stage.className = 'player-stage aspect-fill';
        video.style.width = '100%';
        video.style.height = '100%';
      } else if (aspectState.mode === 'stretch') {
        stage.className = 'player-stage aspect-stretch';
        video.style.width = '100%';
        video.style.height = '100%';
      } else if (targetRatio > 0) {
        stage.className = 'player-stage aspect-ratio';
        const sw = stage.clientWidth || overlay.clientWidth || window.innerWidth;
        const sh = stage.clientHeight || overlay.clientHeight || window.innerHeight;
        if (sw > 0 && sh > 0) {
          if (sw / sh > targetRatio) {
            video.style.height = '100%';
            video.style.width = `${(((targetRatio * sh) / sw) * 100).toFixed(4)}%`;
          } else {
            video.style.width = '100%';
            video.style.height = `${((sw / (targetRatio * sh)) * 100).toFixed(4)}%`;
          }
        } else {
          video.style.width = '100%';
          video.style.height = '100%';
        }
      } else {
        stage.className = 'player-stage';
        video.style.width = '100%';
        video.style.height = '100%';
      }

      const sx = Math.round(aspectState.zoom * aspectState.scaleX * 1000) / 1000;
      const sy = Math.round(aspectState.zoom * aspectState.scaleY * 1000) / 1000;
      video.style.transform = (sx === 1 && sy === 1) ? '' : `scale(${sx}, ${sy})`;

      let baseLabel = preset.label;
      if (aspectState.mode === 'free' && aspectState.customRatio > 0) {
        baseLabel = `${aspectState.ratioW}:${aspectState.ratioH}`;
      }
      const zoomPct = Math.round(aspectState.zoom * 100);
      const isModified = aspectState.mode !== 'fit' || aspectState.zoom !== 1 || aspectState.scaleX !== 1 || aspectState.scaleY !== 1;
      if (btnAspect) {
        btnAspect.textContent = zoomPct !== 100 ? `Tỉ lệ: ${baseLabel} (${zoomPct}%)` : `Tỉ lệ: ${baseLabel}`;
        btnAspect.classList.toggle('active', aspectPopoverOpen || isModified);
        btnAspect.setAttribute('aria-expanded', String(aspectPopoverOpen));
      }

      if (aspectPopEl) {
        aspectPopEl.querySelectorAll('[data-aspect-preset]').forEach(btn => {
          btn.classList.toggle('active', btn.dataset.aspectPreset === aspectState.mode);
        });
        ['zoom', 'scaleX', 'scaleY'].forEach(key => {
          const pct = Math.round(aspectState[key] * 100);
          const lblEl = document.getElementById(`aspectVal_${key}`);
          const rngEl = document.getElementById(`aspectRange_${key}`);
          if (lblEl) lblEl.textContent = `${pct}%`;
          if (rngEl && document.activeElement !== rngEl) rngEl.value = String(pct);
        });
        const wInp = document.getElementById('aspectRatioW');
        const hInp = document.getElementById('aspectRatioH');
        if (wInp && document.activeElement !== wInp) wInp.value = String(aspectState.ratioW);
        if (hInp && document.activeElement !== hInp) hInp.value = String(aspectState.ratioH);
      }
    }

    function setAspectPopover(open) {
      aspectPopoverOpen = !!open;
      if (aspectPopEl) aspectPopEl.classList.toggle('hidden', !aspectPopoverOpen);
      if (aspectPopoverOpen && subStylePopoverOpen) setSubStylePopover(false);
      if (aspectPopoverOpen && drawerOpen) setDrawer(false);
      applyAspectTransform(false);
      wakeHud();
      if (aspectPopoverOpen && gpInteracting && aspectPopEl) {
        const target = aspectPopEl.querySelector('.aspect-preset-btn.active') || aspectPopEl.querySelector('.aspect-preset-btn');
        if (target) setGamepadFocus(target, false);
      } else if (!aspectPopoverOpen && gpFocusedEl && aspectPopEl && aspectPopEl.contains(gpFocusedEl)) {
        clearGamepadFocus();
      }
    }

    function renderPlayerSubStyleBody() {
      if (!subPopBodyEl) return;
      subPopBodyEl.innerHTML = buildSubtitleStyleMarkup('player', true);
      bindSubtitleStyleControls(subPopBodyEl, 'player', (needsRebuild) => {
        if (needsRebuild) renderPlayerSubStyleBody();
        wakeHud();
      });
    }

    function setSubStylePopover(open) {
      subStylePopoverOpen = !!open;
      if (subPopEl) subPopEl.classList.toggle('hidden', !subStylePopoverOpen);
      if (btnSubStyle) {
        btnSubStyle.classList.toggle('active', subStylePopoverOpen);
        btnSubStyle.setAttribute('aria-expanded', String(subStylePopoverOpen));
      }
      if (subStylePopoverOpen) {
        if (aspectPopoverOpen) setAspectPopover(false);
        if (drawerOpen) setDrawer(false);
        renderPlayerSubStyleBody();
      }
      wakeHud();
    }

    if (btnSubStyle) {
      btnSubStyle.onclick = (e) => {
        e.stopPropagation();
        setSubStylePopover(!subStylePopoverOpen);
      };
    }
    const btnCloseSubPop = document.getElementById('btnCloseSubPopover');
    if (btnCloseSubPop) btnCloseSubPop.onclick = () => setSubStylePopover(false);

    if (btnAspect) {
      btnAspect.onclick = (e) => {
        e.stopPropagation();
        setAspectPopover(!aspectPopoverOpen);
      };
    }
    const btnCloseAspect = document.getElementById('btnCloseAspectPopover');
    if (btnCloseAspect) btnCloseAspect.onclick = () => setAspectPopover(false);

    if (aspectPopEl) {
      aspectPopEl.querySelectorAll('[data-aspect-preset]').forEach(btn => {
        btn.onclick = () => {
          aspectState.mode = btn.dataset.aspectPreset;
          if (aspectState.mode !== 'free') aspectState.customRatio = 0;
          applyAspectTransform(true);
          wakeHud();
        };
      });
      aspectPopEl.querySelectorAll('[data-aspect-range]').forEach(rng => {
        rng.oninput = () => {
          const key = rng.dataset.aspectRange;
          aspectState[key] = clampAspectScale((parseFloat(rng.value) || 100) / 100);
          applyAspectTransform(true);
          wakeHud();
        };
      });
      aspectPopEl.querySelectorAll('[data-aspect-step]').forEach(btn => {
        btn.onclick = () => {
          const [key, deltaStr] = String(btn.dataset.aspectStep || '').split(':');
          if (!key) return;
          aspectState[key] = clampAspectScale((aspectState[key] || 1) + (parseFloat(deltaStr) || 0));
          applyAspectTransform(true);
          wakeHud();
        };
      });
      const applyCustomRatio = () => {
        const w = Math.min(100, Math.max(1, parseFloat(document.getElementById('aspectRatioW')?.value) || 16));
        const h = Math.min(100, Math.max(1, parseFloat(document.getElementById('aspectRatioH')?.value) || 9));
        aspectState.ratioW = Math.round(w * 100) / 100;
        aspectState.ratioH = Math.round(h * 100) / 100;
        aspectState.customRatio = aspectState.ratioW / aspectState.ratioH;
        aspectState.mode = 'free';
        applyAspectTransform(true);
        wakeHud();
      };
      const btnApplyRatio = document.getElementById('btnApplyAspectRatio');
      if (btnApplyRatio) btnApplyRatio.onclick = applyCustomRatio;
      const btnResetAspect = document.getElementById('btnResetAspect');
      if (btnResetAspect) btnResetAspect.onclick = () => {
        aspectState = { mode: 'fit', zoom: 1.0, scaleX: 1.0, scaleY: 1.0, ratioW: 16, ratioH: 9, customRatio: 0 };
        applyAspectTransform(true);
        wakeHud();
      };
    }

    onAspectStageResize = () => applyAspectTransform(false);
    window.addEventListener('resize', onAspectStageResize);
    if (typeof ResizeObserver !== 'undefined') {
      aspectResizeObserver = new ResizeObserver(() => applyAspectTransform(false));
      aspectResizeObserver.observe(stage);
    }
    applyAspectTransform(false);

    document.getElementById('btnFailover').onclick = () => {
      const ep = currentEp();
      if (!ep) return;
      const rawUrl = ep.link_m3u8.trim();
      const cleanUrl = resolveStreamUrl(rawUrl, activeSubLang, false);
      const hasVirtualHash = rawUrl.includes('#');
      const isManaged = isManagedStreamUrl(rawUrl);
      const fbUrl = (hasVirtualHash || isManaged) ? resolveStreamUrl(rawUrl, activeSubLang, true) : rawUrl;
      const curPos = video.currentTime || 0;
      curSrcIsClean = !curSrcIsClean;
      attachStream(
        curSrcIsClean ? cleanUrl : fbUrl,
        curSrcIsClean ? 'Tối ưu HD' : ((hasVirtualHash || isManaged) ? 'Dự phòng (Relay)' : 'Dự phòng (Trực tiếp)'),
        rawUrl,
        curPos
      );
      wakeHud();
    };

    document.getElementById('btnPlayerPip').onclick = async () => {
      try {
        if (document.pictureInPictureElement === video) {
          await document.exitPictureInPicture();
        } else if (document.pictureInPictureEnabled && video.requestPictureInPicture) {
          await video.requestPictureInPicture();
        } else {
          toast('Trình phát không hỗ trợ Picture-in-Picture');
        }
      } catch {
        toast('Không thể mở Picture-in-Picture');
      }
      wakeHud();
    };

    document.getElementById('btnPlayerFullscreen').onclick = () => windowOp('fullscreen');
    document.getElementById('btnPlayerDrawer').onclick = () => setDrawer(!drawerOpen);
    document.getElementById('btnCloseDrawer').onclick = () => setDrawer(false);
    document.getElementById('btnPlayerClose').onclick = closePlayer;

    document.getElementById('drawerEpSearch').oninput = (e) => {
      drawerFilter = e.target.value;
      renderDrawer();
    };

    // Preview the pointer position while dragging and defer unbuffered seeks until release.
    const seekFromPointer = (clientX, commit = false) => {
      const rect = scrubWrap.getBoundingClientRect();
      const ratio = rect.width > 0 ? Math.max(0, Math.min(1, (clientX - rect.left) / rect.width)) : 0;
      const dur = Number.isFinite(video.duration) ? video.duration : 0;
      const target = dur > 0 ? ratio * dur : 0;
      scrubTip.style.left = `${ratio * 100}%`;
      scrubTip.textContent = formatTime(target);
      if (!draggingScrub || dur <= 0) return;
      scrubTargetSec = target;
      syncScrubberUi();
      if (commit) {
        scrubCommitLockUntil = Date.now() + 1200;
        if (!isTimeBuffered(target) && hls) {
          try { hls.startLoad(target); } catch {}
        }
        if (Math.abs(video.currentTime - target) > 0.01) video.currentTime = target;
        evaluatePlaybackMarkers(true);
        return;
      }
      const now = performance.now();
      if ((!video.seeking || now - lastLiveScrubAt >= 260) && now - lastLiveScrubAt >= 80 && isTimeBuffered(target)) {
        lastLiveScrubAt = now;
        video.currentTime = target;
      }
    };
    const queueScrubMove = (clientX) => {
      scrubPointerX = clientX;
      if (scrubMoveRaf) return;
      scrubMoveRaf = requestAnimationFrame(() => {
        scrubMoveRaf = 0;
        seekFromPointer(scrubPointerX);
      });
    };
    scrubWrap.addEventListener('click', (e) => {
      e.stopPropagation();
      if (e.detail === 0 && e.clientX === 0 && e.clientY === 0) {
        e.preventDefault();
        togglePlay();
      }
    });
    scrubWrap.addEventListener('dblclick', (e) => {
      e.stopPropagation();
    });
    scrubWrap.addEventListener('pointerdown', (e) => {
      if (e.pointerType === 'mouse' && e.button !== 0) return;
      e.preventDefault();
      e.stopPropagation();
      wasPlayingBeforeScrub = !video.paused;
      draggingScrub = true;
      scrubWrap.classList.add('dragging');
      try { scrubWrap.setPointerCapture(e.pointerId); } catch {}
      seekFromPointer(e.clientX);
      wakeHud();
    });
    scrubWrap.addEventListener('pointermove', (e) => {
      if (!draggingScrub) queueScrubMove(e.clientX);
    });
    const endScrub = (e) => {
      if (!draggingScrub) return;
      e.preventDefault();
      e.stopPropagation();
      cancelAnimationFrame(scrubMoveRaf);
      scrubMoveRaf = 0;
      if (e.type !== 'pointercancel') seekFromPointer(e.clientX, true);
      else scrubCommitLockUntil = 0;
      draggingScrub = false;
      scrubWrap.classList.remove('dragging');
      try {
        if (e.pointerId !== undefined && scrubWrap.hasPointerCapture && scrubWrap.hasPointerCapture(e.pointerId)) {
          scrubWrap.releasePointerCapture(e.pointerId);
        }
      } catch {}
      syncScrubberUi();
      if (wasPlayingBeforeScrub && video.paused) {
        video.play().catch(() => {});
      }
      wasPlayingBeforeScrub = false;
      wakeHud();
    };
    onWindowPointerMove = (e) => {
      if (!draggingScrub) return;
      queueScrubMove(e.clientX);
    };
    onWindowPointerUp = (e) => {
      if (!draggingScrub) return;
      endScrub(e);
    };
    scrubWrap.addEventListener('pointerup', endScrub);
    scrubWrap.addEventListener('pointercancel', endScrub);
    window.addEventListener('pointermove', onWindowPointerMove);
    window.addEventListener('pointerup', onWindowPointerUp);
    window.addEventListener('pointercancel', onWindowPointerUp);

    function evaluatePlaybackMarkers(isFromSeek = false) {
      const t = video.currentTime || 0;
      const dur = video.duration || 0;
      const inProgSkip = Date.now() < programmaticSkipUntil;
      activeSkip = null;
      for (const m of markers) {
        if (!m || typeof m.start !== 'number' || typeof m.end !== 'number') continue;
        const end = m.openEnd && dur > m.start ? dur : m.end;
        if (end <= m.start) continue;
        const mkId = getMarkerKey(m, end);
        const mode = m.mode || (m.type === 'ad' ? 'cut' : 'skip');
        if (mode === 'cut' && state.prefs.autoCutAds && !skippedIds.has(mkId) && t >= m.start && t < end) {
          skippedIds.add(mkId);
          programmaticSkipUntil = Date.now() + 900;
          video.currentTime = end + 0.1;
          toast('Đã bỏ qua quảng cáo');
          return;
        }
        if (mode === 'skip' && state.prefs.introSkip !== 'off' && t >= m.start && t < end) {
          if (isFromSeek && !inProgSkip) {
            skippedIds.delete(mkId);
          }
          if (!skippedIds.has(mkId)) {
            if (state.prefs.introSkip === 'auto' && !isFromSeek) {
              skippedIds.add(mkId);
              programmaticSkipUntil = Date.now() + 900;
              video.currentTime = end + 0.1;
              toast('Đã tự động bỏ qua giới thiệu');
              return;
            }
            activeSkip = { m, end, mkId };
          }
        }
      }

      if (activeSkip) {
        const lbl = activeSkip.m.type === 'outro'
          ? 'Bỏ qua kết thúc (S)'
          : (activeSkip.m.type === 'recap' ? 'Bỏ qua tóm tắt (S)' : (activeSkip.m.type === 'intro' ? 'Bỏ qua phần giới thiệu (S)' : (activeSkip.m.label || 'Bỏ qua mở đầu (S)')));
        skipBtn.innerHTML = `<span>${esc(lbl)}</span>${svgIcon('forward', 14)}`;
        skipBtn.classList.remove('hidden');
        skipBtn.onclick = triggerSkip;
      } else {
        skipBtn.classList.add('hidden');
      }
    }

    // Video lifecycle
    video.onplay = () => { bufferingEl.classList.add('hidden'); updatePlayPauseUi(); evaluatePlaybackMarkers(false); };
    video.onpause = () => { updatePlayPauseUi(); evaluatePlaybackMarkers(false); };
    video.onseeked = () => { syncScrubberUi(); evaluatePlaybackMarkers(true); };
    video.onwaiting = () => { bufferingEl.classList.remove('hidden'); };
    video.onplaying = () => { bufferingEl.classList.add('hidden'); updatePlayPauseUi(); };
    video.oncanplay = () => { bufferingEl.classList.add('hidden'); };
    video.ondurationchange = () => { renderScrubberMarkers(); syncScrubberUi(); evaluatePlaybackMarkers(false); };
    video.onprogress = syncScrubberUi;

    video.ontimeupdate = () => {
      syncScrubberUi();
      if (subDelaySec !== 0 && video.textTracks) {
        for (let i = 0; i < video.textTracks.length; i++) {
          const tt = video.textTracks[i];
          if (tt._mfSelected && !useCustomSubOverlay) shiftCuesInTrack(tt, subDelaySec);
        }
      }
      if (useCustomSubOverlay) renderFallbackSubCue();
      evaluatePlaybackMarkers(false);
      saveCurrentProgress(false);
    };

    video.onended = () => {
      saveCurrentProgress(true);
      const srv = currentSrv();
      if (state.prefs.autoNext && episodeIndex + 1 < srv.server_data.length) {
        stepEpisode(1);
      } else {
        updatePlayPauseUi();
      }
    };

    playerCtrl._setActive({
      get drawerOpen() { return drawerOpen; },
      setDrawer,
      get aspectOpen() { return aspectPopoverOpen; },
      setAspectPopover,
      get subStyleOpen() { return subStylePopoverOpen; },
      setSubStylePopover,
      close: closePlayer,
      togglePlay,
      seekBy,
      adjustVolume,
      toggleMute,
      toggleFullscreen: () => windowOp('fullscreen'),
      stepEpisode,
      triggerSkip,
      cycleSubtitle, toggleSubtitle,
      adjustSubDelay: (delta) => setSubtitleDelay(subDelaySec + delta, true),
      resetSubDelay: () => setSubtitleDelay(0, true)
    });

    loadCurrentEpisode(true);
  }

  const UPDATE_SNOOZE_KEY = 'mf.updateSnooze';
  const UPDATE_SNOOZE_MS = 24 * 60 * 60 * 1000;

  function compareSemver(a, b) {
    const [av, preA] = String(a || '0').replace(/^v/i, '').split('+')[0].split('-');
    const [bv, preB] = String(b || '0').replace(/^v/i, '').split('+')[0].split('-');
    const pa = av.split('.').map(x => parseInt(x, 10) || 0);
    const pb = bv.split('.').map(x => parseInt(x, 10) || 0);
    const len = Math.max(pa.length, pb.length, 3);
    for (let i = 0; i < len; i++) {
      const va = pa[i] || 0;
      const vb = pb[i] || 0;
      if (va > vb) return 1;
      if (va < vb) return -1;
    }
    if (preA === preB) return 0;
    if (!preA) return 1;
    if (!preB) return -1;
    return preA.localeCompare(preB, 'en', { numeric: true });
  }

  function formatSizeMb(bytes) {
    const n = Number(bytes);
    if (!Number.isFinite(n) || n <= 0) return '';
    return `${(n / (1024 * 1024)).toFixed(1)} MB`;
  }

  async function openExternalUrl(url) {
    if (!url) return;
    try {
      const r = await api(`/__desktop/open-url?url=${encodeURIComponent(url)}`);
      if (r && r.ok) return;
    } catch {}
    try { window.open(url, '_blank', 'noopener'); } catch {}
  }

  function copyCommandText(cmd) {
    if (navigator.clipboard && navigator.clipboard.writeText) {
      navigator.clipboard.writeText(cmd).then(() => {
        toast(tr('Đã sao chép lệnh cài đặt', 'Install command copied'));
      }).catch(() => fallbackCopyText(cmd));
    } else {
      fallbackCopyText(cmd);
    }
  }

  function fallbackCopyText(text) {
    try {
      const ta = document.createElement('textarea');
      ta.value = text;
      ta.style.position = 'fixed';
      ta.style.opacity = '0';
      document.body.appendChild(ta);
      ta.select();
      document.execCommand('copy');
      ta.remove();
      toast(tr('Đã sao chép lệnh cài đặt', 'Install command copied'));
    } catch {
      toast(tr('Không thể sao chép tự động', 'Copy failed'));
    }
  }

  function resolvePlatformDownloadTarget(info) {
    const ai = state.appInfo || {};
    const os = String(ai.os || 'windows').toLowerCase();
    const pkg = String(ai.pkgFormat || '').toLowerCase();
    const fallbackUrl = info.releasePageUrl || 'https://github.com/Maniakov132414/ManiFlix-Desktop/releases/latest';

    if (os === 'windows') {
      return {
        id: 'win',
        label: tr('Tải ManiFlix.exe (Windows)', 'Download ManiFlix.exe (Windows)'),
        sub: formatSizeMb(info.windowsSizeBytes),
        url: info.windowsExeUrl || fallbackUrl,
        isDeb: false
      };
    }
    if (os === 'macos') {
      return {
        id: 'mac',
        label: tr('Tải ManiFlix-macOS.dmg (macOS)', 'Download ManiFlix-macOS.dmg (macOS)'),
        sub: formatSizeMb(info.macosSizeBytes),
        url: info.macosDmgUrl || fallbackUrl,
        isDeb: false
      };
    }
    if (os === 'linux' && pkg === 'deb') {
      return {
        id: 'deb',
        label: tr('Tải ManiFlix-Linux-amd64.deb (Ubuntu / Debian)', 'Download ManiFlix-Linux-amd64.deb (Ubuntu / Debian)'),
        sub: formatSizeMb(info.linuxDebSizeBytes),
        url: info.linuxDebUrl || fallbackUrl,
        isDeb: true
      };
    }
    return {
      id: 'appimage',
      label: tr('Tải ManiFlix-Linux-x86_64.AppImage (Linux / Steam Deck)', 'Download ManiFlix-Linux-x86_64.AppImage (Linux / Steam Deck)'),
      sub: formatSizeMb(info.linuxAppImageSizeBytes),
      url: info.linuxAppImageUrl || fallbackUrl,
      isDeb: false
    };
  }

  function closeDesktopUpdateModal() {
    if (state.activeUpdateForce) return;
    state.activeUpdateForce = false;
    const root = document.getElementById('modalRoot');
    if (root) root.innerHTML = '';
    restoreGamepadFocusIfActive();
  }

  function openDesktopUpdateModal(info, isForce) {
    const root = document.getElementById('modalRoot');
    if (!root || !info) return;
    state.activeUpdateForce = !!isForce;

    const currentVer = (state.appInfo && state.appInfo.version) || APP_VERSION;
    const latestVer = String(info.latestVersion || currentVer).replace(/^v/i, '');
    const primary = resolvePlatformDownloadTarget(info);
    const fallbackUrl = info.releasePageUrl || 'https://github.com/Maniakov132414/ManiFlix-Desktop/releases/latest';

    const allTargets = [
      { id: 'win', label: 'Windows (.exe)', size: formatSizeMb(info.windowsSizeBytes), url: info.windowsExeUrl },
      { id: 'mac', label: 'macOS (.dmg)', size: formatSizeMb(info.macosSizeBytes), url: info.macosDmgUrl },
      { id: 'appimage', label: 'Linux / Steam Deck (.AppImage)', size: formatSizeMb(info.linuxAppImageSizeBytes), url: info.linuxAppImageUrl },
      { id: 'deb', label: 'Ubuntu / Debian (.deb)', size: formatSizeMb(info.linuxDebSizeBytes), url: info.linuxDebUrl }
    ].filter(t => t.url);

    const notesRaw = String(info.releaseNotes || info.notes || '').trim();
    const notesHtml = notesRaw
      ? esc(notesRaw).replace(/\n/g, '<br/>')
      : esc(tr(
          'Phiên bản mới đã sẵn sàng với nhiều cải tiến tốc độ tải phim, bộ nhớ đệm thông minh và độ ổn định trình phát.',
          'A new release is ready with faster startup caching, smoother playback, and desktop stability improvements.'
        ));

    const debHintCmd = 'sudo apt install ./ManiFlix-Linux-amd64.deb';

    root.innerHTML = `
      <div class="modal-backdrop update-backdrop" id="updateBackdrop" data-force-update="${isForce ? 'true' : 'false'}">
        <div class="modal-card update-modal-card" role="dialog" aria-modal="true" data-force-update="${isForce ? 'true' : 'false'}">
          <div class="update-modal-glow"></div>
          <div class="update-modal-hdr">
            <div style="display:flex;align-items:center;gap:10px;min-width:0">
              <div class="update-app-badge">M</div>
              <div style="min-width:0">
                <div style="display:flex;align-items:center;gap:7px;flex-wrap:wrap">
                  <strong style="font-size:17px">${esc(info.title || `ManiFlix Desktop v${latestVer}`)}</strong>
                  <span class="update-tier-pill ${isForce ? 'force' : 'soft'}">${isForce ? tr('Bắt buộc cập nhật', 'Required Update') : tr('Bản cập nhật mới', 'Update Available')}</span>
                </div>
                <div class="s-sub" style="margin-top:3px">v${esc(currentVer)} (Build ${APP_BUILD}) → <strong style="color:var(--accent)">v${esc(latestVer)}</strong></div>
              </div>
            </div>
            ${isForce ? '' : `<button class="p-btn p-btn-icon" id="btnCloseUpdateModal" title="Đóng (Esc)">${svgIcon('close', 14)}</button>`}
          </div>

          <div class="update-notes-box">${notesHtml}</div>

          <div class="update-actions-col">
            <button class="btn-accent update-primary-btn" id="btnUpdatePrimary">
              ${svgIcon('cloudUp', 16)}
              <span>${esc(primary.label)}${primary.sub ? ` (${esc(primary.sub)})` : ''}</span>
            </button>

            ${primary.isDeb ? `
              <div class="update-deb-hint">
                <code>${debHintCmd}</code>
                <button class="tb-btn" id="btnCopyDebCmd">${tr('Sao chép', 'Copy')}</button>
              </div>` : ''}

            <div class="update-secondary-row">
              ${isForce ? '' : `<button class="btn-glass update-snooze-btn" id="btnUpdateSnooze">${tr('Nhắc lại sau 24 giờ', 'Remind me in 24h')}</button>`}
              <button class="tb-btn" id="btnToggleOtherFormats" style="padding:9px 12px;border-radius:10px">
                <span>${tr('Các bản tải PC khác', 'Other PC formats')}</span>
                ${svgIcon('chevDown', 13)}
              </button>
            </div>

            <div class="update-other-formats hidden" id="updateOtherFormats">
              ${allTargets.map(t => `
                <button class="tb-btn update-alt-btn" data-dl-url="${esc(t.url)}">
                  <span>${esc(t.label)}</span>
                  <span class="s-sub">${esc(t.size || '')}</span>
                </button>`).join('')}
              ${!primary.isDeb && info.linuxDebUrl ? `
                <div class="update-deb-hint" style="margin-top:4px">
                  <code>${debHintCmd}</code>
                  <button class="tb-btn" id="btnCopyDebCmdAlt">${tr('Sao chép', 'Copy')}</button>
                </div>` : ''}
              <button class="tb-btn update-alt-btn" data-dl-url="${esc(fallbackUrl)}">
                <span>${tr('Mở trang phát hành GitHub Releases', 'Open GitHub Releases')}</span>
                <span class="s-sub">↗</span>
              </button>
            </div>
          </div>
        </div>
      </div>`;

    const primaryBtn = document.getElementById('btnUpdatePrimary');
    if (primaryBtn) primaryBtn.onclick = () => openExternalUrl(primary.url);

    const copyBtn = document.getElementById('btnCopyDebCmd');
    if (copyBtn) copyBtn.onclick = () => copyCommandText(debHintCmd);

    const copyAltBtn = document.getElementById('btnCopyDebCmdAlt');
    if (copyAltBtn) copyAltBtn.onclick = () => copyCommandText(debHintCmd);

    const toggleBtn = document.getElementById('btnToggleOtherFormats');
    const otherPanel = document.getElementById('updateOtherFormats');
    if (toggleBtn && otherPanel) {
      toggleBtn.onclick = () => otherPanel.classList.toggle('hidden');
    }

    root.querySelectorAll('[data-dl-url]').forEach(btn => {
      btn.onclick = () => openExternalUrl(btn.dataset.dlUrl);
    });

    if (!isForce) {
      const closeBtn = document.getElementById('btnCloseUpdateModal');
      if (closeBtn) closeBtn.onclick = closeDesktopUpdateModal;

      const backdrop = document.getElementById('updateBackdrop');
      if (backdrop) {
        backdrop.onclick = (e) => {
          if (e.target.id === 'updateBackdrop') closeDesktopUpdateModal();
        };
      }

      const snoozeBtn = document.getElementById('btnUpdateSnooze');
      if (snoozeBtn) {
        snoozeBtn.onclick = () => {
          localStorage.setItem(UPDATE_SNOOZE_KEY, JSON.stringify({
            version: latestVer,
            until: Date.now() + UPDATE_SNOOZE_MS
          }));
          closeDesktopUpdateModal();
          toast(tr('Sẽ nhắc cập nhật lại sau 24 giờ', 'Will remind again in 24 hours'));
        };
      }
    }

    if (gpInteracting && primaryBtn) {
      setGamepadFocus(primaryBtn, false);
    }
  }

  async function checkDesktopForUpdates(manual = false) {
    if (state.updateChecking) return;
    state.updateChecking = true;
    if (manual && state.tab === 'settings') render();
    try {
      const [appInfoRes, verRes] = await Promise.all([
        api('/__desktop/appinfo').catch(() => null),
        api('/api/desktop/version', { cache: 'no-store' })
      ]);
      if (appInfoRes && appInfoRes.ok) {
        state.appInfo = appInfoRes;
      }
      state.updateInfo = verRes;

      const currentVer = (state.appInfo && state.appInfo.version) || APP_VERSION;
      const latestVer = String(verRes.latestVersion || currentVer).replace(/^v/i, '');
      const hasUpdate = compareSemver(latestVer, currentVer) > 0;
      const minReq = verRes.minRequiredVersion ? String(verRes.minRequiredVersion).replace(/^v/i, '') : '';
      const isForce = !!(verRes.forceUpdate || verRes.mode === 'force' || (minReq && compareSemver(currentVer, minReq) < 0));

      if (!hasUpdate) {
        state.updateStatus = tr(`Đang ở phiên bản mới nhất (${currentVer})`, `Up to date (${currentVer})`);
        if (manual) toast(state.updateStatus);
      } else {
        state.updateStatus = tr(`Đã có bản mới: v${latestVer}`, `New version available: v${latestVer}`);
        if (!manual && !isForce) {
          const snooze = safeJsonParse(localStorage.getItem(UPDATE_SNOOZE_KEY) || 'null', null);
          if (snooze && snooze.version === latestVer && Number(snooze.until) > Date.now()) {
            return;
          }
        }
        openDesktopUpdateModal(verRes, isForce);
      }
    } catch {
      state.updateStatus = tr('Không thể kiểm tra cập nhật lúc này', 'Unable to check for updates');
      if (manual) toast(state.updateStatus);
    } finally {
      state.updateChecking = false;
      if (state.tab === 'settings' && state.settingsSubPage === 'main') {
        const lbl = document.getElementById('updateStatusText');
        if (lbl) lbl.textContent = state.updateStatus || tr('Nhấn để kiểm tra phiên bản mới nhất', 'Click to check for the latest release');
        render();
      }
    }
  }

  function openAuthModal() {
    const root = document.getElementById('modalRoot');
    let reg = false;
    const draw = () => {
      root.innerHTML = `
        <div class="modal-backdrop" id="authBackdrop">
          <div class="modal-card">
            <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:12px">
              <strong>${state.user ? 'Tài khoản' : (reg ? 'Đăng ký' : 'Đăng nhập')}</strong>
              <button class="tb-btn" id="btnCloseAuth">${svgIcon('close', 13)}</button>
            </div>
            ${state.user ? `
              <div class="s-sub" style="margin-bottom:12px">Đang đăng nhập: <strong>@${esc(state.user.username)}</strong></div>
              <button class="btn-accent" style="width:100%" id="btnDoLogout">Đăng xuất</button>
            ` : `
              <div class="seg-tabs" style="grid-template-columns:1fr 1fr">
                <button class="seg-btn ${!reg?'active':''}" id="tabLogin">Đăng nhập</button>
                <button class="seg-btn ${reg?'active':''}" id="tabReg">Đăng ký</button>
              </div>
              <div style="display:flex;flex-direction:column;gap:8px">
                <input id="authUser" class="search-input" placeholder="Tên đăng nhập" />
                ${reg ? `<input id="authDisp" class="search-input" placeholder="Tên hiển thị" />` : ''}
                <input id="authPass" type="password" class="search-input" placeholder="Mật khẩu" />
                <div id="authErr" style="color:#ff453a;font-size:12px"></div>
                <button class="btn-accent" id="btnAuthSubmit">${reg ? 'Tạo tài khoản' : 'Đăng nhập'}</button>
              </div>
            `}
          </div>
        </div>`;

      document.getElementById('btnCloseAuth').onclick = () => { root.innerHTML = ''; };
      document.getElementById('authBackdrop').onclick = (e) => { if (e.target.id === 'authBackdrop') root.innerHTML = ''; };
      if (state.user) {
        document.getElementById('btnDoLogout').onclick = () => {
          state.token = ''; state.user = null; state.favorites = [];
          localStorage.removeItem('mf.token');
          updateAccountUI();
          root.innerHTML = '';
          render();
        };
      } else {
        document.getElementById('tabLogin').onclick = () => { reg = false; draw(); };
        document.getElementById('tabReg').onclick = () => { reg = true; draw(); };
        document.getElementById('btnAuthSubmit').onclick = async () => {
          const username = document.getElementById('authUser').value.trim();
          const password = document.getElementById('authPass').value;
          const displayName = reg ? document.getElementById('authDisp').value.trim() : '';
          try {
            const r = await api(reg ? '/api/auth/register' : '/api/auth/login', {
              method: 'POST',
              json: reg ? { username, password, displayName: displayName || username } : { username, password }
            });
            if (r.token) {
              state.token = r.token;
              state.user = r.user;
              localStorage.setItem('mf.token', r.token);
              if (r.user?.themeConfig) applyServerTheme(r.user.themeConfig);
              await refreshLibrary();
              updateAccountUI();
              root.innerHTML = '';
              render();
              toast('Đăng nhập thành công');
            } else {
              document.getElementById('authErr').textContent = r.error || 'Lỗi đăng nhập';
            }
          } catch (e) {
            document.getElementById('authErr').textContent = e.message;
          }
        };
      }
    };
    draw();
  }

  let gpInteracting = false;
  let gpFocusedEl = null;
  let gpFocusRestoreSelector = '';

  function restoreGamepadFocusIfActive() {
    if (!gpInteracting || playerCtrl.isOpen()) return;
    if (gpFocusedEl && document.body.contains(gpFocusedEl) && gpFocusedEl.offsetParent !== null) {
      gpFocusedEl.classList.add('mf-gp-focus');
      return;
    }
    if (gpFocusRestoreSelector) {
      try {
        const candidate = document.querySelector(gpFocusRestoreSelector);
        if (candidate && candidate.offsetParent !== null) {
          setGamepadFocus(candidate, false);
          return;
        }
      } catch {}
    }
    const fallback = getDefaultBrowsingFocusTarget();
    if (fallback) setGamepadFocus(fallback, false);
  }

  function render() {
    const adm = isAdminUser(state.user);
    document.querySelectorAll('.nav-item, .bnav-item').forEach(btn => {
      btn.classList.toggle('active', btn.dataset.tab === state.tab);
      if (btn.dataset.tab === 'secret') {
        btn.hidden = !secretEnabled;
        btn.style.display = secretEnabled ? '' : 'none';
      } else if (btn.dataset.tab === 'admin') {
        btn.hidden = !adm;
        btn.style.display = adm ? '' : 'none';
      }
    });

    const mc = document.getElementById('mainContent');
    if (state.detailSlug) {
      mc.innerHTML = renderDetail();
    } else if (state.tab === 'discover') {
      mc.innerHTML = renderDiscover();
    } else if (state.tab === 'search') {
      mc.innerHTML = renderSearch();
    } else if (state.tab === 'music') {
      if (!mc.querySelector('#musicFrame')) {
        mc.innerHTML = '<iframe id="musicFrame" title="Nhạc" src="/Music" allow="autoplay; fullscreen" style="display:block;width:100%;height:calc(100vh - 110px);border:0"></iframe>';
      }
    } else if (state.tab === 'library') {
      mc.innerHTML = renderLibrary();
    } else if (state.tab === 'upcoming') {
      mc.innerHTML = renderUpcomingView();
    } else if (state.tab === 'secret') {
      mc.innerHTML = renderSecretCatalog();
    } else if (state.tab === 'admin' && adm) {
      mc.innerHTML = renderAdminPanel(false);
    } else if (state.tab === 'monitor') {
      mc.innerHTML = renderMonitorSubPage(false);
    } else {
      mc.innerHTML = renderSettings();
    }
    bindDynamicEvents();
    requestAnimationFrame(() => {
      mountSeasonalCarousels();
      mountSeasonalOrnaments();
      syncSeasonalParticles();
    });
    if (isMonitorVisible()) {
      drawChart('canvasNetSpeed', state.monitor.dlSeries, state.monitor.ulSeries, '#30D158', '#0A84FF');
      drawChart('canvasPingLoad', state.monitor.pingSeries, state.monitor.serverCpuSeries, '#FF9F0A', '#FA2D48');
    }
    restoreGamepadFocusIfActive();
  }

  function bindDynamicEvents() {
    const genreForm = document.getElementById('secretGenreForm');
    if (genreForm) genreForm.onsubmit = event => {
      event.preventDefault();
      searchSecretGenres(genreForm.elements.query.value.trim());
    };
    document.querySelectorAll('[data-secret-genre]').forEach(button => {
      button.onclick = () => {
        secretFilter = button.dataset.secretGenre;
        loadSecretCatalog();
      };
    });
    document.querySelectorAll('[data-secret-page]').forEach(button => {
      button.onclick = () => loadSecretCatalog(Number(button.dataset.secretPage));
    });
    const secretToggle = document.getElementById('btnSecretMode');
    if (secretToggle) secretToggle.style.display = secretSettingsOpens >= 5 ? '' : 'none';
    if (secretToggle) secretToggle.onclick = async () => {
      if (!secretEnabled && !await confirmSecretMode()) return;
      secretEnabled = !secretEnabled;
      localStorage.setItem(secretPreference, secretEnabled ? '1' : '0');
      secretRequest++;
      secretItems = null;
      render();
      document.getElementById('btnSecretMode')?.focus();
    };
    const mc = document.getElementById('mainContent');
    bindHeroEvents();

    mc.querySelectorAll('[data-cat]').forEach(el => {
      el.onclick = () => selectCategory(el.dataset.cat);
    });
    mc.querySelectorAll('[data-rail-target]').forEach(btn => {
      btn.onclick = () => {
        const rail = document.getElementById(btn.dataset.railTarget);
        const dir = parseInt(btn.dataset.railDir, 10) || 1;
        if (rail) rail.scrollBy({ left: dir * 520, behavior: 'smooth' });
      };
    });

    const btnMoreDisc = document.getElementById('btnLoadMoreDiscover');
    if (btnMoreDisc) btnMoreDisc.onclick = loadMoreDiscover;
    const btnSeasonalToggle = document.getElementById('btnSeasonalToggleAll');
    if (btnSeasonalToggle) btnSeasonalToggle.onclick = () => {
      state.seasonal.expanded = !state.seasonal.expanded;
      render();
    };
    const btnRandomSeason = document.getElementById('btnRandomSeason');
    if (btnRandomSeason) btnRandomSeason.onclick = pickRandomSeasonalMovie;
    const btnMoreCat = document.getElementById('btnLoadMoreCat');
    if (btnMoreCat) btnMoreCat.onclick = loadMoreCategory;
    const btnMoreSearch = document.getElementById('btnLoadMoreSearch');
    if (btnMoreSearch) btnMoreSearch.onclick = loadMoreSearch;

    const backBtn = document.getElementById('btnDetailBack');
    if (backBtn) backBtn.onclick = () => { state.detailSlug = null; state.detailError = ''; state.detailLoading = false; render(); };

    const retryDetailBtn = document.getElementById('btnDetailRetry');
    if (retryDetailBtn && state.detailSlug) retryDetailBtn.onclick = () => openDetail(state.detailSlug);

    mc.querySelectorAll('[data-up-home-type]').forEach(btn => {
      btn.onclick = () => {
        state.upcoming.homeTypeFilter = btn.dataset.upHomeType || 'all';
        render();
      };
    });
    const btnUpSeeAll = document.getElementById('btnUpHomeSeeAll');
    if (btnUpSeeAll) btnUpSeeAll.onclick = () => switchTab('upcoming');

    mc.querySelectorAll('[data-up-subtab]').forEach(btn => {
      btn.onclick = () => {
        state.upcoming.subTab = btn.dataset.upSubtab || 'upcoming';
        render();
      };
    });
    mc.querySelectorAll('[data-up-full-type]').forEach(btn => {
      btn.onclick = () => {
        state.upcoming.typeFilter = btn.dataset.upFullType || 'all';
        render();
      };
    });
    mc.querySelectorAll('[data-up-sort]').forEach(btn => {
      btn.onclick = () => {
        state.upcoming.sort = btn.dataset.upSort || 'hype';
        render();
      };
    });
    const btnUpRetry = document.getElementById('btnUpcomingRetry');
    if (btnUpRetry) btnUpRetry.onclick = () => loadUpcomingData();

    mc.querySelectorAll('[data-up-remind]').forEach(btn => {
      btn.onclick = (e) => {
        e.stopPropagation();
        const id = btn.getAttribute('data-up-remind');
        const item = findUpcomingItemById(id);
        if (item) toggleUpcomingReminder(item);
      };
    });
    mc.querySelectorAll('.up-card[data-up-id]').forEach(card => {
      card.onclick = (e) => {
        if (e.target.closest('[data-up-remind]')) return;
        const id = card.getAttribute('data-up-id');
        const item = findUpcomingItemById(id);
        if (!item) return;
        if (state.tab === 'upcoming' && state.upcoming.subTab === 'available' && item.lifecycle === 'available' && item.availableSlug) {
          openDetail(item.availableSlug);
          return;
        }
        openUpcomingDetailModal(item);
      };
    });

    const toggleFr = document.getElementById('btnToggleFranchise');
    if (toggleFr) toggleFr.onclick = () => { state.franchiseExpanded = !state.franchiseExpanded; render(); };

    mc.querySelectorAll('[data-srv-idx]').forEach(el => {
      el.onclick = () => { state.selectedServerIdx = parseInt(el.dataset.srvIdx, 10) || 0; render(); };
    });

    const bindDetailEpPlay = () => {
      mc.querySelectorAll('[data-play-ep]').forEach(el => {
        el.onclick = () => {
          const epIdx = parseInt(el.dataset.playEp, 10) || 0;
          openPlayer(state.detailData.movie, state.detailData.episodes || [], state.selectedServerIdx, epIdx);
        };
      });
    };
    bindDetailEpPlay();

    const epSearch = document.getElementById('epSearchInput');
    if (epSearch && state.detailData?.movie) {
      epSearch.oninput = (e) => {
        state.epFilter = e.target.value;
        const m = state.detailData.movie;
        const srv = (state.detailData.episodes || [])[state.selectedServerIdx] || { server_data: [] };
        const hist = state.history.find(h => h.slug === m.slug);
        const grid = document.getElementById('detailEpGrid');
        if (grid) {
          grid.innerHTML = buildEpisodeButtonsHtml(m.slug, srv.server_data, hist ? hist.episodeIndex : -1);
          bindDetailEpPlay();
        }
      };
    }

    const dPlay = document.getElementById('btnDetailPlay');
    if (dPlay) dPlay.onclick = () => {
      const m = state.detailData.movie;
      const srv = (state.detailData.episodes || [])[state.selectedServerIdx] || { server_data: [] };
      const hist = state.history.find(h => h.slug === m.slug);
      const epIdx = hist && Number.isInteger(hist.episodeIndex) && hist.episodeIndex < srv.server_data.length ? hist.episodeIndex : 0;
      openPlayer(m, state.detailData.episodes || [], state.selectedServerIdx, epIdx);
    };
    const dFav = document.getElementById('btnDetailFav');
    if (dFav) dFav.onclick = async () => {
      if (!state.token) { openAuthModal(); return; }
      const m = state.detailData.movie;
      try {
        const r = await api('/api/user/favorites/toggle', {
          method: 'POST',
          json: { slug: m.slug, name: m.name, poster: m.poster_url || m.thumb_url || '', year: m.year || 0, quality: m.quality || 'HD', lang: m.lang || 'Vietsub' }
        });
        if (Array.isArray(r.favorites)) state.favorites = r.favorites;
        dFav.innerHTML = `${svgIcon('bookmark', 14)}<span>${isFavorite(m.slug) ? 'Đã lưu' : 'Lưu'}</span>`;
      } catch {}
    };
    const dLike = document.getElementById('btnDetailLike');
    if (dLike && state.detailData?.movie) {
      dLike.onclick = async () => {
        const slug = state.detailData.movie.slug;
        try {
          const r = await api(`/api/movie/${encodeURIComponent(slug)}/like`, { method: 'POST' });
          state.detailCommunity.likes = Number(r?.likes) || 0;
          state.detailCommunity.userLiked = Boolean(r?.userLiked);
          dLike.classList.toggle('active', state.detailCommunity.userLiked);
          const cntEl = document.getElementById('detailLikeCount');
          if (cntEl) cntEl.textContent = String(state.detailCommunity.likes);
        } catch {
          toast('Không thể cập nhật lượt thích');
        }
      };
    }
    const cAuthor = document.getElementById('commentAuthorInput');
    if (cAuthor) cAuthor.oninput = (e) => { state.detailCommentAuthor = e.target.value; };
    const cText = document.getElementById('commentTextInput');
    if (cText) cText.oninput = (e) => { state.detailCommentText = e.target.value; };
    const cSubmit = document.getElementById('btnSubmitComment');
    if (cSubmit && state.detailData?.movie) {
      cSubmit.onclick = async () => {
        if (state.detailCommunityBusy) return;
        const slug = state.detailData.movie.slug;
        const text = (document.getElementById('commentTextInput')?.value || state.detailCommentText || '').trim();
        const authorName = state.user
          ? (state.user.displayName || state.user.username)
          : (document.getElementById('commentAuthorInput')?.value || state.detailCommentAuthor || '').trim();
        if (!text) { toast('Vui lòng nhập nội dung bình luận!'); return; }
        state.detailCommunityBusy = true;
        render();
        try {
          const r = await api(`/api/movie/${encodeURIComponent(slug)}/comment`, {
            method: 'POST',
            json: { text, authorName }
          });
          if (Array.isArray(r?.comments)) {
            state.detailCommunity.comments = r.comments;
            state.detailCommentText = '';
            toast('Đã gửi bình luận!');
          } else if (r?.error) {
            toast(r.error);
          }
        } catch (e) {
          toast('Lỗi gửi bình luận: ' + e.message);
        } finally {
          state.detailCommunityBusy = false;
          render();
        }
      };
    }
    const dBlock = document.getElementById('btnDetailBlock');
    if (dBlock) dBlock.onclick = () => {
      const m = state.detailData.movie;
      if (!isBlocked(m.slug)) {
        state.blocked.unshift({ slug: m.slug, name: m.name, poster: m.poster_url || m.thumb_url });
        localStorage.setItem('mf.blocked', JSON.stringify(state.blocked));
      }
      state.detailSlug = null;
      toast(`Đã ẩn "${m.name}"`);
      render();
    };

    const sInput = document.getElementById('searchInput');
    if (sInput) {
      sInput.oninput = (e) => {
        clearTimeout(searchDebounce);
        const val = e.target.value;
        searchDebounce = setTimeout(() => runSearch(val), 340);
      };
      sInput.onkeydown = (e) => { if (e.key === 'Enter') runSearch(sInput.value); };
    }
    const sBtn = document.getElementById('btnRunSearch');
    if (sBtn) sBtn.onclick = () => runSearch(document.getElementById('searchInput').value);
    mc.querySelectorAll('[data-search-topic]').forEach(el => {
      el.onclick = () => runSearch(el.dataset.searchTopic);
    });

    mc.querySelectorAll('[data-lib-seg]').forEach(el => {
      el.onclick = () => { state.librarySeg = el.dataset.libSeg; render(); };
    });
    const libLogin = document.getElementById('btnLibLogin');
    if (libLogin) libLogin.onclick = openAuthModal;
    mc.querySelectorAll('[data-del-hist]').forEach(el => {
      el.onclick = (e) => {
        e.stopPropagation();
        const slug = el.dataset.delHist;
        state.history = state.history.filter(x => x.slug !== slug);
        localStorage.setItem('mf.history', JSON.stringify(state.history));
        if (state.token) api('/api/user/history/delete', { method: 'POST', json: { slug } }).catch(() => {});
        render();
      };
    });
    mc.querySelectorAll('[data-unblock]').forEach(el => {
      el.onclick = () => {
        state.blocked = state.blocked.filter(b => b.slug !== el.dataset.unblock);
        localStorage.setItem('mf.blocked', JSON.stringify(state.blocked));
        render();
      };
    });

    const sAuth = document.getElementById('btnSettingsAuth');
    if (sAuth) sAuth.onclick = openAuthModal;
    mc.querySelectorAll('[data-subpage]').forEach(el => {
      el.onclick = () => {
        state.settingsSubPage = el.dataset.subpage;
        if (state.settingsSubPage === 'monitor') startMonitorLoop(); else stopMonitorLoop();
        if (state.settingsSubPage === 'admin') {
          loadAdminSection(state.admin.subTab);
          return;
        }
        render();
      };
    });

    // Admin Panel bindings
    mc.querySelectorAll('[data-adm-sub]').forEach(btn => {
      btn.onclick = () => loadAdminSection(btn.dataset.admSub);
    });
    const btnAdmRefresh = document.getElementById('btnAdmRefresh');
    if (btnAdmRefresh) btnAdmRefresh.onclick = () => loadAdminSection(state.admin.subTab);
    const btnAdmRetry = document.getElementById('btnAdminRetry');
    if (btnAdmRetry) btnAdmRetry.onclick = () => loadAdminSection(state.admin.subTab);

    const btnAdmSendNotif = document.getElementById('btnAdmSendNotif');
    if (btnAdmSendNotif) {
      btnAdmSendNotif.onclick = async () => {
        const msg = (document.getElementById('admNotifMsg')?.value || '').trim();
        if (!msg) { toast('Vui lòng nhập nội dung thông báo'); return; }
        try {
          await api('/api/admin/announcements', {
            method: 'POST',
            json: {
              level: document.getElementById('admNotifLevel')?.value || 'info',
              title: (document.getElementById('admNotifTitle')?.value || '').trim(),
              message: msg,
              linkUrl: (document.getElementById('admNotifLink')?.value || '').trim()
            }
          });
          try { localStorage.removeItem('mf_dismissed_notice_id'); } catch {}
          checkActiveAnnouncement(true);
          toast('Đã phát thông báo!');
          loadAdminSection('notify');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    }
    mc.querySelectorAll('[data-adm-tog]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api('/api/admin/announcements/toggle', { method: 'POST', json: { id: btn.dataset.admTog } });
          loadAdminSection('notify');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });
    mc.querySelectorAll('[data-adm-del]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api(`/api/admin/announcements/${encodeURIComponent(btn.dataset.admDel)}`, { method: 'DELETE' });
          loadAdminSection('notify');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });

    mc.querySelectorAll('[data-adm-urole]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api('/api/admin/users/role', { method: 'POST', json: { username: btn.dataset.admUrole, isAdmin: btn.dataset.val === '1' } });
          loadAdminSection('users');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });
    mc.querySelectorAll('[data-adm-umute]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api('/api/admin/users/status', { method: 'POST', json: { username: btn.dataset.admUmute, commentBanned: btn.dataset.val === '1' } });
          loadAdminSection('users');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });
    mc.querySelectorAll('[data-adm-uban]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api('/api/admin/users/status', { method: 'POST', json: { username: btn.dataset.admUban, banned: btn.dataset.val === '1' } });
          loadAdminSection('users');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });

    mc.querySelectorAll('[data-adm-delcmt]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api('/api/admin/comments', { method: 'DELETE', json: { slug: btn.dataset.admDelslug, id: btn.dataset.admDelcmt } });
          loadAdminSection('comments');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });

    mc.querySelectorAll('[data-adm-repact]').forEach(btn => {
      btn.onclick = async () => {
        const id = btn.dataset.admRepid;
        const action = btn.dataset.admRepact;
        const overrideType = document.getElementById(`admRepType_${id}`)?.value;
        const overrideMode = document.getElementById(`admRepMode_${id}`)?.value;
        try {
          await api('/api/admin/reports/action', { method: 'POST', json: { id, action, overrideType, overrideMode } });
          toast(action === 'approve' ? 'Đã duyệt mốc cắt QC!' : 'Đã từ chối báo cáo');
          loadAdminSection('ads');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });
    const btnAddMk = document.getElementById('btnAdmAddMarker');
    if (btnAddMk) {
      btnAddMk.onclick = async () => {
        const slug = (document.getElementById('admMkSlug')?.value || '').trim();
        const ep = (document.getElementById('admMkEp')?.value || '').trim();
        const type = document.getElementById('admMkType')?.value || 'ad';
        const label = (document.getElementById('admMkLabel')?.value || '').trim();
        const start = parseFloat(document.getElementById('admMkStart')?.value || '');
        const end = parseFloat(document.getElementById('admMkEnd')?.value || '');
        if (!slug || !ep || !Number.isFinite(start) || !Number.isFinite(end)) {
          toast('Vui lòng điền đủ Slug, Tập, Bắt đầu, Kết thúc');
          return;
        }
        try {
          await api('/api/admin/markers', { method: 'POST', json: { slug, ep, type, start, end, label } });
          toast('Đã thêm mốc thời gian!');
          loadAdminSection('ads');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    }
    mc.querySelectorAll('[data-adm-delmk-slug]').forEach(btn => {
      btn.onclick = async () => {
        try {
          await api('/api/admin/markers', {
            method: 'DELETE',
            json: {
              slug: btn.dataset.admDelmkSlug,
              ep: btn.dataset.admDelmkEp,
              start: parseFloat(btn.dataset.admDelmkStart)
            }
          });
          toast('Đã xóa mốc thời gian!');
          loadAdminSection('ads');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    });

    const btnFund = document.getElementById('btnAdmFundToggle');
    if (btnFund) {
      btnFund.onclick = async () => {
        try {
          await api('/api/admin/fund-banner', { method: 'POST', json: { enabled: btnFund.dataset.fundNext === '1' } });
          loadAdminSection('system');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    }
    const btnClrCache = document.getElementById('btnAdmClearCache');
    if (btnClrCache) {
      btnClrCache.onclick = async () => {
        try {
          await api('/api/admin/cache/clear', { method: 'POST', json: {} });
          toast('Đã xóa cache phim trên máy chủ!');
        } catch (e) { toast('Lỗi: ' + e.message); }
      };
    }

    const bindChk = (id, key, onChange) => {
      const el = document.getElementById(id);
      if (el) el.onchange = () => { state.prefs[key] = el.checked; savePrefs(); if (onChange) onChange(); };
    };
    const selUiLang = document.getElementById('selUiLang');
    if (selUiLang) selUiLang.onchange = () => { state.prefs.uiLang = selUiLang.value; savePrefs(); render(); };
    const selDefSub = document.getElementById('selDefaultSub');
    if (selDefSub) selDefSub.onchange = () => { state.prefs.defaultSubLang = selDefSub.value; savePrefs(); };
    const settingsSubWrap = document.getElementById('settingsSubStyleWrap');
    if (settingsSubWrap) bindSubtitleStyleControls(settingsSubWrap, 'settings');
    bindChk('chkAutoAds', 'autoCutAds');
    bindChk('chkAutoNext', 'autoNext');
    bindChk('chkAmbient', 'ambient', () => render());
    const bindSeasonalChk = (id) => {
      const el = document.getElementById(id);
      if (!el) return;
      el.onchange = () => {
        state.seasonal.enabled = el.checked;
        try { localStorage.setItem(LS_SEASONAL_ENABLED, state.seasonal.enabled ? '1' : '0'); } catch {}
        applyTheme();
        syncSeasonalParticles();
        render();
      };
    };
    bindSeasonalChk('chkSeasonalTheme');
    bindSeasonalChk('chkSeasonalThemeSub');
    const selIntro = document.getElementById('selIntroSkip');
    if (selIntro) selIntro.onchange = () => { state.prefs.introSkip = selIntro.value; savePrefs(); };
    const selCols = document.getElementById('selPhoneCols');
    if (selCols) selCols.onchange = () => { state.prefs.phoneCols = parseInt(selCols.value, 10) || 3; savePrefs(); render(); };
    const btnReset = document.getElementById('btnResetPrefs');
    if (btnReset) btnReset.onclick = () => {
      state.prefs = normalizeThemePrefs({
        ambient: true,
        phoneCols: 3,
        autoCutAds: true,
        introSkip: 'button',
        autoNext: true,
        uiLang: state.prefs.uiLang || 'vi',
        defaultSubLang: state.prefs.defaultSubLang || 'vi',
        langOnboarded: state.prefs.langOnboarded,
        subColor: '#ffffff',
        subFont: ''
      });
      state.seasonal.enabled = true;
      try { localStorage.setItem(LS_SEASONAL_ENABLED, '1'); } catch {}
      savePrefs(); toast('Đã đặt lại mặc định'); render();
    };
    const btnChkUpd = document.getElementById('btnCheckUpdates');
    if (btnChkUpd) btnChkUpd.onclick = () => checkDesktopForUpdates(true);

    mc.querySelectorAll('[data-theme-polarity]').forEach(el => {
      el.onclick = () => {
        const nextMode = el.dataset.themePolarity === 'light' ? 'light' : 'dark';
        const curPr = THEME_PRESETS.find(p => p.id === state.prefs.presetId) || THEME_PRESETS[0];
        const pol = nextMode === 'light' ? curPr.light : curPr.dark;
        state.prefs.presetId = curPr.id;
        state.prefs.themeMode = nextMode;
        state.prefs.accent = pol.accent;
        state.prefs.accent2 = pol.accent2;
        state.prefs.bg = pol.bg;
        state.prefs.surface = pol.surface;
        savePrefs(); render();
      };
    });
    mc.querySelectorAll('[data-preset]').forEach(el => {
      el.onclick = () => {
        const pr = THEME_PRESETS.find(p => p.id === el.dataset.preset);
        if (!pr) return;
        const isLight = resolvedPalette().isLight;
        const pol = isLight ? pr.light : pr.dark;
        state.prefs.presetId = pr.id;
        state.prefs.themeMode = isLight ? 'light' : 'dark';
        state.prefs.accent = pol.accent;
        state.prefs.accent2 = pol.accent2;
        state.prefs.bg = pol.bg;
        state.prefs.surface = pol.surface;
        savePrefs(); render();
      };
    });
    const bindColor = (id, key) => {
      const el = document.getElementById(id);
      if (!el) return;
      el.oninput = () => {
        state.prefs.presetId = 'custom';
        state.prefs[key] = el.value;
        state.prefs.themeMode = hexLuminance(state.prefs.bg) > 0.55 ? 'light' : 'dark';
        savePrefs();
      };
      el.onchange = () => {
        state.prefs.presetId = 'custom';
        state.prefs[key] = el.value;
        state.prefs.themeMode = hexLuminance(state.prefs.bg) > 0.55 ? 'light' : 'dark';
        savePrefs(); render();
      };
    };
    bindColor('pickAccent', 'accent');
    bindColor('pickAccent2', 'accent2');
    bindColor('pickBg', 'bg');
    bindColor('pickSurface', 'surface');
    const btnSyncTheme = document.getElementById('btnSyncTheme');
    if (btnSyncTheme) btnSyncTheme.onclick = async () => {
      try {
        const pal = resolvedPalette();
        const payload = {
          presetId: pal.presetId,
          accent: pal.accent,
          accent2: pal.accent2,
          bg: pal.bg,
          surface: pal.surface
        };
        await api('/api/user/theme', { method: 'POST', json: Object.assign({ themeConfig: payload }, payload) });
        toast('Đã đồng bộ giao diện lên tài khoản');
      } catch { toast('Lỗi đồng bộ giao diện'); }
    };

    const btnProbe = document.getElementById('btnToggleProbe');
    if (btnProbe) btnProbe.onclick = () => {
      state.monitor.liveProbe = !state.monitor.liveProbe;
      refreshMonitorChartsIfVisible();
    };
    const btnSpeed = document.getElementById('btnRunSpeedtest');
    if (btnSpeed) btnSpeed.onclick = () => { toast('Đang đo Speedtest...'); pollMonitor('full'); };
  }

  function sidebarTabs() {
    const tabs = ['discover', 'search', 'music', 'library', 'upcoming', 'monitor'];
    if (secretEnabled) tabs.push('secret');
    if (isAdminUser(state.user)) tabs.push('admin');
    return [...tabs, 'settings'];
  }

  function switchTab(nextTab) {
    if (!sidebarTabs().includes(nextTab)) return;
    if (nextTab === 'search' && state.tab === 'music' && !state.detailSlug) {
      const frame = document.getElementById('musicFrame');
      if (frame) {
        const focus = () => frame.contentDocument?.getElementById('mfMusicRoot')?.focusMusicSearch?.();
        if (frame.contentDocument?.getElementById('mfMusicRoot')) focus();
        else frame.addEventListener('load', focus, { once: true });
        return;
      }
    }
    if (nextTab === 'settings' && state.tab !== 'settings') secretSettingsOpens++;
    state.tab = nextTab;
    state.detailSlug = null;
    state.detailError = '';
    state.detailLoading = false;
    if (nextTab === 'settings') state.settingsSubPage = 'main';
    if (nextTab === 'monitor' || (nextTab === 'settings' && state.settingsSubPage === 'monitor')) {
      startMonitorLoop();
    } else {
      stopMonitorLoop();
    }
    render();
    if (nextTab === 'upcoming' && !state.upcoming.loaded && !state.upcoming.loading) loadUpcomingData();
    if (nextTab === 'admin') loadAdminSection(state.admin.subTab);
    if (nextTab === "secret" && !secretItems) loadSecretCatalog();
  }

  function focusSearchTab() {
    switchTab('search');
    const inp = document.getElementById('searchInput');
    if (inp) {
      inp.focus();
      inp.select();
      if (gpInteracting) setGamepadFocus(inp, false);
    }
  }

  function showPlayerKeys(parent,title,rows){
    const help=document.createElement('dialog');
    help.className='mf-key-help';
    help.setAttribute('aria-label',title);
    help.innerHTML='<style>'+
      'dialog.mf-key-help{box-sizing:border-box;margin:auto;width:min(414px,92vw);max-height:85vh;overflow:auto;border:1px solid #ffffff24;border-radius:22px;padding:22px;background:#19191ff7;color:#fff;box-shadow:0 18px 80px #0009;font:15px/1.45 system-ui;text-align:left}'+
      '.mf-key-help::backdrop{background:#0008}.mf-key-help>div{display:flex;align-items:center;justify-content:space-between;gap:12px;padding:11px 0;border-top:1px solid #ffffff15}'+
      '.mf-key-help>div:first-of-type{font-size:19px;font-weight:700;border:none;padding-top:0}.mf-key-help button{background:#ffffff16;border:0;border-radius:50%;color:white;font-size:23px;width:34px;height:34px;cursor:pointer}'+
      '.mf-key-help kbd{display:inline-block;min-width:18px;text-align:center;font:600 13px/23px system-ui;border:1px solid #ffffff2e;background:#ffffff10;border-radius:6px;padding:0 6px;margin:2px;color:white}.mf-key-help span{flex-shrink:0}</style>'+
      '<div><b></b><button type="button" aria-label="Đóng">×</button></div>';
    help.querySelector('b').textContent=title;
    for(const [label,keys] of rows){
      const row=document.createElement('div'),group=document.createElement('span');
      row.textContent=label;
      for(const key of keys.split('|')){
        const k=document.createElement('kbd');k.textContent=key;group.append(k);
      }
      row.append(group);help.append(row);
    }
    help.querySelector('button').onclick=()=>help.close();
    help.addEventListener('click',e=>{if(e.target===help)help.close()});
    help.onclose=()=>help.remove();
    parent.append(help);help.showModal();
  }
  function helpShortcut(e){
    return (e.ctrlKey||e.metaKey)&&!e.shiftKey&&!e.altKey&&(e.code==='Slash'||e.key==='/');
  }
  document.addEventListener('keydown', (e) => {
    if(e.defaultPrevented||e.isComposing)return;
    const guide=document.querySelector('.mf-key-help[open]');
    if(guide){
      if(helpShortcut(e)){e.preventDefault();if(!e.repeat)guide.close()}
      return;
    }
    if (e.key === 'F11') {
      e.preventDefault();
      windowOp('fullscreen');
      return;
    }

    if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
      e.preventDefault();
      if (!playerCtrl.isOpen()) focusSearchTab();
      return;
    }

    if (e.key === 'Escape') {
      if (state.desktop.fullscreen) {
        e.preventDefault();
        windowOp('unfullscreen');
        return;
      }
      if (playerCtrl.isSubStyleOpen()) {
        e.preventDefault();
        playerCtrl.closeSubStyle();
        return;
      }
      if (playerCtrl.isAspectOpen()) {
        e.preventDefault();
        playerCtrl.closeAspect();
        return;
      }
      if (playerCtrl.isDrawerOpen()) {
        e.preventDefault();
        playerCtrl.closeDrawer();
        return;
      }
      if (playerCtrl.isOpen()) {
        e.preventDefault();
        playerCtrl.close();
        return;
      }
      if (state.upcoming.notifPopoverOpen) {
        e.preventDefault();
        closeUpcomingNotifPopover();
        return;
      }
      const modalRoot = document.getElementById('modalRoot');
      if (modalRoot && modalRoot.innerHTML.trim()) {
        e.preventDefault();
        if (state.activeUpdateForce || modalRoot.querySelector('[data-force-update="true"]')) {
          return;
        }
        modalRoot.innerHTML = '';
        return;
      }
      if (state.detailSlug) {
        e.preventDefault();
        state.detailSlug = null;
        render();
        return;
      }
      if (state.tab === 'settings' && state.settingsSubPage !== 'main') {
        e.preventDefault();
        state.settingsSubPage = 'main';
        stopMonitorLoop();
        render();
        return;
      }
      return;
    }

    const activeEl = document.activeElement;
    const activeTag = activeEl?.tagName;
    const isTyping = activeTag === 'INPUT' || activeTag === 'TEXTAREA' || activeTag === 'SELECT';
    if (isTyping || activeEl?.isContentEditable) return;
    if (helpShortcut(e) && playerCtrl.isOpen()) {
      e.preventDefault();
      if(!e.repeat)showPlayerKeys(document.fullscreenElement||document.body,'Phím tắt xem phim',[
        ['Phát hoặc tạm dừng','K|Space'],['Lùi 10 giây','←|J'],['Tiến 10 giây','→|L'],
        ['Toàn màn hình','F'],['Bật hoặc tắt phụ đề','C'],['Chỉnh âm lượng','↑|↓'],['Bật hoặc tắt tiếng','M'],
        ['Tập trước hoặc sau','P|N'],['Bỏ qua đoạn giới thiệu','S'],['Chỉnh thời gian phụ đề','[|]'],
        ['Mở hoặc đóng hướng dẫn','Ctrl + /'],['Đóng cửa sổ','Esc']
      ]);
      return;
    }
    if (e.altKey || e.ctrlKey || e.metaKey) return;
    if (e.repeat && ['KeyC','KeyK','KeyF','KeyM','Space','KeyN','KeyP'].includes(e.code)) { e.preventDefault(); return; }

    if (e.key === '/' && !playerCtrl.isOpen()) {
      e.preventDefault();
      focusSearchTab();
      return;
    }

    if (!playerCtrl.isOpen()) return;

    if (e.code === 'Space' && activeTag === 'BUTTON' && (activeEl?.closest('#playerAspectPopover') || activeEl?.closest('#playerSubPopover'))) {
      return;
    }

    if (e.key === 'Enter') {
      const tag = document.activeElement?.tagName;
      if (tag !== 'BUTTON' && tag !== 'INPUT' && tag !== 'SELECT' && tag !== 'TEXTAREA') {
        e.preventDefault();
        playerCtrl.togglePlay();
        return;
      }
    }

    const k = e.key.toLowerCase();
    if (e.code === 'Space' || k === 'k') {
      e.preventDefault();
      playerCtrl.togglePlay();
    } else if (e.key === 'ArrowLeft' || k === 'j') {
      e.preventDefault();
      playerCtrl.seekBy(-10);
    } else if (e.key === 'ArrowRight' || k === 'l') {
      e.preventDefault();
      playerCtrl.seekBy(10);
    } else if (e.key === 'ArrowUp') {
      e.preventDefault();
      playerCtrl.adjustVolume(0.05);
    } else if (e.key === 'ArrowDown') {
      e.preventDefault();
      playerCtrl.adjustVolume(-0.05);
    } else if (k === 'm') {
      e.preventDefault();
      playerCtrl.toggleMute();
    } else if (k === 'f') {
      e.preventDefault();
      playerCtrl.toggleFullscreen();
    } else if (k === 'n') {
      e.preventDefault();
      playerCtrl.nextEp();
    } else if (k === 'p') {
      e.preventDefault();
      playerCtrl.prevEp();
    } else if (k === 's') {
      e.preventDefault();
      playerCtrl.triggerSkip();
    } else if (k === 'c') {
      e.preventDefault();
      playerCtrl.toggleSubtitle();
    } else if (e.key === '[') {
      e.preventDefault();
      playerCtrl.adjustSubDelay(-0.5);
    } else if (e.key === ']') {
      e.preventDefault();
      playerCtrl.adjustSubDelay(0.5);
    } else if (e.key === '\\') {
      e.preventDefault();
      playerCtrl.resetSubDelay();
    }
  });

  document.querySelectorAll('.nav-item, .bnav-item').forEach(btn => {
    btn.onclick = () => switchTab(btn.dataset.tab);
  });

  const btnBellEl = document.getElementById('btnUpcomingBell');
  if (btnBellEl) {
    btnBellEl.onclick = (e) => {
      e.stopPropagation();
      toggleUpcomingNotifPopover();
    };
  }
  document.addEventListener('click', () => {
    if (state.upcoming.notifPopoverOpen) closeUpcomingNotifPopover();
  });
  const btnRndEl = document.getElementById('btnRandomMovie');
  if (btnRndEl) btnRndEl.onclick = openRandomMovieModal;
  document.getElementById('btnFullscreen').onclick = () => windowOp('fullscreen');
  document.getElementById('btnAccount').onclick = openAuthModal;
  document.getElementById('sidebarUserCard').onclick = openAuthModal;

  const mainContentEl = document.getElementById('mainContent');
  if (mainContentEl) {
    mainContentEl.addEventListener('click', (e) => {
      if (e.target.closest('[data-del-hist]') || e.target.closest('[data-unblock]')) return;
      const card = e.target.closest('[data-slug]');
      if (card && card.dataset.slug) {
        openDetail(card.dataset.slug);
      }
    });

    let lastHoveredSlug = '';
    mainContentEl.addEventListener('pointerover', (e) => {
      const target = e.target.closest('[data-slug], [data-open-slug], [data-hero-play]');
      const slug = target?.dataset?.slug || target?.dataset?.openSlug || target?.dataset?.heroPlay || '';
      if (slug && slug !== lastHoveredSlug) {
        lastHoveredSlug = slug;
        schedulePrefetchMovie(slug);
      }
    }, { passive: true });
    mainContentEl.addEventListener('pointerout', (e) => {
      const cur = e.target.closest('[data-slug], [data-open-slug], [data-hero-play]');
      if (!cur) return;
      const rel = e.relatedTarget && typeof e.relatedTarget.closest === 'function'
        ? e.relatedTarget.closest('[data-slug], [data-open-slug], [data-hero-play]')
        : null;
      if (rel !== cur) {
        lastHoveredSlug = '';
        cancelPrefetchMovie();
      }
    }, { passive: true });
  }

  // Zero-Overhead 60fps Gamepad Engine (Steam Deck / Xbox / DualSense — 0% CPU when disconnected)
  const GP_FOCUS_SELECTOR = '.nav-item, .bnav-item, .cat-chip, .hero-btn, .movie-card, .up-card, .up-subtab, .up-bell-btn, .ep-btn, .hist-row, .s-row.clickable, .sidebar-user-card, button:not([disabled]), select, input';
  let gpRafId = 0;
  let gpPrevBtns = {};
  let gpActiveDir = null;
  let gpNextRepeatAt = 0;

  function hasConnectedGamepad() {
    if (!navigator.getGamepads) return false;
    try {
      const pads = navigator.getGamepads();
      if (!pads) return false;
      for (let i = 0; i < pads.length; i++) {
        if (pads[i] && pads[i].connected) return true;
      }
    } catch {}
    return false;
  }

  function updateSidebarGamepadBadge(connected) {
    const badge = document.getElementById('sidebarGamepadBadge');
    if (badge) badge.classList.toggle('hidden', !connected);
  }

  function clearGamepadFocus() {
    document.querySelectorAll('.mf-gp-focus').forEach(el => el.classList.remove('mf-gp-focus'));
    gpFocusedEl = null;
    gpFocusRestoreSelector = '';
  }

  function setGamepadFocus(el, scroll = true) {
    if (!el) return;
    gpInteracting = true;
    document.querySelectorAll('.mf-gp-focus').forEach(n => {
      if (n !== el) n.classList.remove('mf-gp-focus');
    });
    el.classList.add('mf-gp-focus');
    gpFocusedEl = el;
    if (el.id) {
      gpFocusRestoreSelector = '#' + el.id;
    } else if (el.dataset && el.dataset.tab) {
      gpFocusRestoreSelector = `.nav-item[data-tab="${el.dataset.tab}"]`;
    } else {
      gpFocusRestoreSelector = '';
    }
    if (scroll && typeof el.scrollIntoView === 'function') {
      el.scrollIntoView({ block: 'nearest', inline: 'nearest', behavior: 'smooth' });
    }
    const pfSlug = el.dataset && (el.dataset.slug || el.dataset.openSlug || el.dataset.heroPlay);
    if (pfSlug) {
      schedulePrefetchMovie(pfSlug);
    }
  }

  function getVisibleFocusableCandidates() {
    const aspectPop = playerCtrl.isAspectOpen() ? document.getElementById('playerAspectPopover') : null;
    const subPop = playerCtrl.isSubStyleOpen() ? document.getElementById('playerSubPopover') : null;
    const modalRoot = document.getElementById('modalRoot');
    const activeModal = modalRoot && modalRoot.querySelector('.modal-card');
    const scopeRoot = aspectPop || subPop || activeModal || document;
    const rawList = scopeRoot.querySelectorAll(GP_FOCUS_SELECTOR);
    const results = [];
    const maxY = window.innerHeight + 520;
    const maxX = window.innerWidth + 520;
    for (let i = 0; i < rawList.length; i++) {
      const el = rawList[i];
      if (el.disabled || el.closest('.hidden')) continue;
      const rect = el.getBoundingClientRect();
      if (rect.width < 6 || rect.height < 6) continue;
      if (rect.bottom < -420 || rect.top > maxY || rect.right < -320 || rect.left > maxX) continue;
      results.push({ el, rect });
    }
    return results;
  }

  function getDefaultBrowsingFocusTarget() {
    if (playerCtrl.isAspectOpen()) {
      const pop = document.getElementById('playerAspectPopover');
      return (pop && (pop.querySelector('.aspect-preset-btn.active') || pop.querySelector('button:not([disabled])'))) || null;
    }
    const modalRoot = document.getElementById('modalRoot');
    const modalBtn = modalRoot && modalRoot.querySelector('.modal-card button:not([disabled]), .modal-card input');
    if (modalBtn) return modalBtn;
    if (state.detailSlug) {
      return document.getElementById('btnDetailPlay') || document.getElementById('btnDetailBack');
    }
    if (state.tab === 'search') {
      return document.getElementById('searchInput');
    }
    return (
      document.getElementById('btnHeroPlay') ||
      document.querySelector('#mainContent .movie-card') ||
      document.querySelector('.sidebar .nav-item.active') ||
      document.querySelector('.bottom-nav .bnav-item.active')
    );
  }

  function moveSpatialFocus(dx, dy) {
    const candidates = getVisibleFocusableCandidates();
    if (!candidates.length) return;
    if (!gpFocusedEl || !document.body.contains(gpFocusedEl)) {
      const first = getDefaultBrowsingFocusTarget() || candidates[0].el;
      setGamepadFocus(first, true);
      return;
    }

    const curRect = gpFocusedEl.getBoundingClientRect();
    const cx = curRect.left + curRect.width * 0.5;
    const cy = curRect.top + curRect.height * 0.5;
    let bestEl = null;
    let bestScore = Infinity;

    for (let i = 0; i < candidates.length; i++) {
      const { el, rect } = candidates[i];
      if (el === gpFocusedEl) continue;
      const tx = rect.left + rect.width * 0.5;
      const ty = rect.top + rect.height * 0.5;
      const vx = tx - cx;
      const vy = ty - cy;
      const proj = vx * dx + vy * dy;
      if (proj <= 6) continue;

      const ortho = Math.abs(vx * dy - vy * dx);
      const overlap = dx !== 0
        ? (Math.min(curRect.bottom, rect.bottom) - Math.max(curRect.top, rect.top))
        : (Math.min(curRect.right, rect.right) - Math.max(curRect.left, rect.left));
      const sameLane = overlap > 4;
      const score = proj + (sameLane ? ortho * 0.35 : ortho * 2.5 + 110);
      if (score < bestScore) {
        bestScore = score;
        bestEl = el;
      }
    }

    if (bestEl) {
      setGamepadFocus(bestEl, true);
    }
  }

  function activateGamepadFocusedElement() {
    if (!gpFocusedEl || !document.body.contains(gpFocusedEl)) {
      const def = getDefaultBrowsingFocusTarget();
      if (def) setGamepadFocus(def, true);
      return;
    }
    const el = gpFocusedEl;
    if (el.tagName === 'SELECT' && el.options && el.options.length > 0) {
      el.selectedIndex = (el.selectedIndex + 1) % el.options.length;
      el.dispatchEvent(new Event('change', { bubbles: true }));
      const optText = el.options[el.selectedIndex]?.textContent || '';
      if (optText) toast(optText);
      return;
    }
    if (el.tagName === 'INPUT' && el.type !== 'checkbox' && el.type !== 'color') {
      el.focus();
      el.click();
      return;
    }
    el.click();
  }

  function handleGamepadBackInBrowser() {
    const modalRoot = document.getElementById('modalRoot');
    if (modalRoot && modalRoot.innerHTML.trim()) {
      if (state.activeUpdateForce || modalRoot.querySelector('[data-force-update="true"]')) {
        return;
      }
      if (!state.prefs.langOnboarded) {
        state.prefs.langOnboarded = true;
        savePrefs();
      }
      modalRoot.innerHTML = '';
      restoreGamepadFocusIfActive();
      return;
    }
    if (document.activeElement && (document.activeElement.tagName === 'INPUT' || document.activeElement.tagName === 'SELECT')) {
      document.activeElement.blur();
      return;
    }
    if (state.detailSlug) {
      state.detailSlug = null;
      render();
      return;
    }
    if (state.tab === 'settings' && state.settingsSubPage !== 'main') {
      state.settingsSubPage = 'main';
      stopMonitorLoop();
      render();
    }
  }

  function cycleSidebarTab(delta) {
    const modalRoot = document.getElementById('modalRoot');
    if (modalRoot && modalRoot.innerHTML.trim()) modalRoot.innerHTML = '';
    const tabs = sidebarTabs();
    const curIdx = Math.max(0, tabs.indexOf(state.tab));
    const nextIdx = (curIdx + delta + tabs.length) % tabs.length;
    const nextTab = tabs[nextIdx];
    switchTab(nextTab);
    const navBtn = document.querySelector(`.sidebar .nav-item[data-tab="${nextTab}"]`) || document.querySelector(`.bottom-nav .bnav-item[data-tab="${nextTab}"]`);
    if (navBtn && navBtn.offsetParent !== null) {
      setGamepadFocus(navBtn, false);
    }
  }

  function dispatchGamepadDirection(dir) {
    if (playerCtrl.isOpen()) {
      if (playerCtrl.isSubStyleOpen()) {
        if (dir === 'left') moveSpatialFocus(-1, 0);
        else if (dir === 'right') moveSpatialFocus(1, 0);
        else if (dir === 'up') moveSpatialFocus(0, -1);
        else if (dir === 'down') moveSpatialFocus(0, 1);
        return;
      }
      if (playerCtrl.isAspectOpen()) {
        if (gpFocusedEl && gpFocusedEl.tagName === 'INPUT' && gpFocusedEl.type === 'range' && (dir === 'left' || dir === 'right')) {
          const curVal = parseFloat(gpFocusedEl.value) || 100;
          const nextVal = Math.min(200, Math.max(50, curVal + (dir === 'right' ? 5 : -5)));
          gpFocusedEl.value = String(nextVal);
          gpFocusedEl.dispatchEvent(new Event('input', { bubbles: true }));
          return;
        }
        if (dir === 'left') moveSpatialFocus(-1, 0);
        else if (dir === 'right') moveSpatialFocus(1, 0);
        else if (dir === 'up') moveSpatialFocus(0, -1);
        else if (dir === 'down') moveSpatialFocus(0, 1);
        return;
      }
      if (dir === 'left') playerCtrl.seekBy(-10);
      else if (dir === 'right') playerCtrl.seekBy(10);
      else if (dir === 'up') playerCtrl.adjustVolume(0.05);
      else if (dir === 'down') playerCtrl.adjustVolume(-0.05);
      return;
    }
    if (dir === 'left') moveSpatialFocus(-1, 0);
    else if (dir === 'right') moveSpatialFocus(1, 0);
    else if (dir === 'up') moveSpatialFocus(0, -1);
    else if (dir === 'down') moveSpatialFocus(0, 1);
  }

  function dispatchGamepadButtonDown(btnIndex) {
    gpInteracting = true;
    if (playerCtrl.isOpen()) {
      if (playerCtrl.isSubStyleOpen()) {
        if (btnIndex === 0) activateGamepadFocusedElement();
        else if (btnIndex === 1) { playerCtrl.closeSubStyle(); clearGamepadFocus(); }
        return;
      }
      if (playerCtrl.isAspectOpen()) {
        if (btnIndex === 0) activateGamepadFocusedElement();
        else if (btnIndex === 1) { playerCtrl.closeAspect(); clearGamepadFocus(); }
        return;
      }
      if (btnIndex === 0) playerCtrl.togglePlay();
      else if (btnIndex === 1) playerCtrl.close();
      else if (btnIndex === 2) playerCtrl.toggleFullscreen();
      else if (btnIndex === 3) playerCtrl.cycleSubtitle();
      else if (btnIndex === 4) playerCtrl.prevEp();
      else if (btnIndex === 5) playerCtrl.nextEp();
      else if (btnIndex === 9) playerCtrl.triggerSkip();
      return;
    }

    if (btnIndex === 0) activateGamepadFocusedElement();
    else if (btnIndex === 1) handleGamepadBackInBrowser();
    else if (btnIndex === 2) windowOp('fullscreen');
    else if (btnIndex === 3) focusSearchTab();
    else if (btnIndex === 4) cycleSidebarTab(-1);
    else if (btnIndex === 5) cycleSidebarTab(1);
  }

  function pollGamepads(now) {
    if (!hasConnectedGamepad()) {
      gpRafId = 0;
      gpPrevBtns = {};
      gpActiveDir = null;
      updateSidebarGamepadBadge(false);
      return;
    }

    const pads = navigator.getGamepads ? navigator.getGamepads() : [];
    let detectedDir = null;

    for (let p = 0; p < pads.length; p++) {
      const pad = pads[p];
      if (!pad || !pad.connected) continue;

      const prev = gpPrevBtns[pad.index] || [];
      const next = [];
      const btns = pad.buttons || [];
      for (let b = 0; b < btns.length; b++) {
        const btn = btns[b];
        const pressed = !!(btn && (btn.pressed || btn.value > 0.6));
        next[b] = pressed;
        if (pressed && !prev[b] && b <= 11) {
          dispatchGamepadButtonDown(b);
        }
      }
      gpPrevBtns[pad.index] = next;

      if (!detectedDir) {
        const axX = (pad.axes && pad.axes.length > 0) ? pad.axes[0] : 0;
        const axY = (pad.axes && pad.axes.length > 1) ? pad.axes[1] : 0;
        const thresh = gpActiveDir ? 0.36 : 0.52;
        if ((btns[12] && btns[12].pressed) || axY < -thresh) detectedDir = 'up';
        else if ((btns[13] && btns[13].pressed) || axY > thresh) detectedDir = 'down';
        else if ((btns[14] && btns[14].pressed) || axX < -thresh) detectedDir = 'left';
        else if ((btns[15] && btns[15].pressed) || axX > thresh) detectedDir = 'right';
      }
    }

    if (detectedDir) {
      if (detectedDir !== gpActiveDir) {
        gpActiveDir = detectedDir;
        gpNextRepeatAt = now + 330;
        dispatchGamepadDirection(detectedDir);
      } else if (now >= gpNextRepeatAt) {
        gpNextRepeatAt = now + 150;
        dispatchGamepadDirection(detectedDir);
      }
    } else {
      gpActiveDir = null;
      gpNextRepeatAt = 0;
    }

    gpRafId = requestAnimationFrame(pollGamepads);
  }

  function startGamepadLoop() {
    updateSidebarGamepadBadge(true);
    if (!gpRafId) {
      gpRafId = requestAnimationFrame(pollGamepads);
    }
  }

  function stopGamepadLoop() {
    if (gpRafId) {
      cancelAnimationFrame(gpRafId);
      gpRafId = 0;
    }
    gpPrevBtns = {};
    gpActiveDir = null;
    gpInteracting = false;
    clearGamepadFocus();
    updateSidebarGamepadBadge(false);
  }

  window.addEventListener('gamepadconnected', () => {
    startGamepadLoop();
    toast('Đã kết nối tay cầm 60fps');
    if (!playerCtrl.isOpen() && !gpFocusedEl) {
      const first = getDefaultBrowsingFocusTarget();
      if (first) setGamepadFocus(first, false);
    }
    if (isMonitorVisible()) render();
  });

  window.addEventListener('gamepaddisconnected', () => {
    if (!hasConnectedGamepad()) {
      stopGamepadLoop();
      if (isMonitorVisible()) render();
    }
  });

  document.addEventListener('pointerdown', () => {
    if (gpFocusedEl) {
      gpInteracting = false;
      clearGamepadFocus();
    }
  }, { passive: true });

  let resizeRaf = 0;
  window.addEventListener('resize', () => {
    if (resizeRaf) return;
    resizeRaf = requestAnimationFrame(() => {
      resizeRaf = 0;
      const was = isDesktopLayout();
      syncDesktopChrome();
      if (was !== isDesktopLayout()) render();
      else mountSeasonalOrnaments();
    });
  }, { passive: true });

  document.addEventListener('visibilitychange', () => {
    if (!document.hidden) syncSeasonalParticles();
  });

  const modalRootObsEl = document.getElementById('modalRoot');
  if (modalRootObsEl) {
    new MutationObserver(() => syncSeasonalParticles()).observe(modalRootObsEl, { childList: true });
  }
  const playerRootObsEl = document.getElementById('playerRoot');
  if (playerRootObsEl) {
    new MutationObserver(() => syncSeasonalParticles()).observe(playerRootObsEl, { childList: true });
  }

  applyTheme();
  restoreSavedCustomFonts();
  syncDesktopChrome();
  updateAccountUI();
  updateUpcomingBellBadge();
  bootstrapAuth();
  loadDiscover();
  loadUpcomingData();
  checkActiveAnnouncement(false);
  resetHeroAutoTimer();
  setInterval(checkUpcomingReminders, 5 * 60 * 1000);
  setTimeout(() => checkDesktopForUpdates(false), 600);
  if (!state.prefs.langOnboarded) {
    setTimeout(() => openDesktopLanguageModal(true), 200);
  }
})();
