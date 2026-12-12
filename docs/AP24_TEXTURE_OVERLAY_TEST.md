# AP24 texture test – external overlay record

Code baseline: e2e870a943dc304b588f2fddd2f68ddfd73b1a5e. The user-approved 15 textures from UN Armor pics.zip were assigned visually, registered to the existing 256×256 AP23 texture bounds, and widened smoothly in the lower side contour. The exact binary textures are in the delivered AP24 test ZIP, not synchronized into this Git branch (connector lacks binary file transfer from local workspace). Do NOT package this branch alone as AP24. Keep the final AP24 ZIP as the reference for future approved-overlay packaging. No DLL rebuild was needed: both DLLs and every unmodified file are byte-identical to AP23. All 29 protected asset hashes were checked against the updated manifest in the final package, 15 explicitly changed, 14 retained, plus preview. XML and archive integrity passed. No runtime test, no verified gene-scaling compatibility. North views are approximations, not genuine verified back views.

Final ZIP: UN_Peacekeepers_v0.3.6-alpha_AP24_Test_RW1.7.zip
SHA256: 52f95b472cbcfa48259c73864e85d9a1a5a920f8828117ff77840731e7033a57
Base ZIP SHA256: 9222016b4e840bc0ab76148bc1f122dca70d8e3dbb5f4ad0dd36ded8e389a0d2

| Worn texture | Input time 13: | New SHA256 |
|---|---|---|
| UNArmor_Male_south.png | 05:35 | 8a729e55cbded491f12706e66633d5f475861b9a20adb93bcd045734b1081f69 |
| UNArmor_Male_north.png | 05:17 | 96f7a1fd37fd5e22efad192e1b37e6f9113afaac3144cc510b08a7af287c599f |
| UNArmor_Male_east.png | 05:47 | 489470268940084a83e30dad058b448e6acbbe146295b2d73ad65aab962f4bc2 |
| UNArmor_Female_south.png | 05:22 | 09880a03c9695304fb1e6bb255aaf3b1010388b4a642d91f683576dadbf30f49 |
| UNArmor_Female_north.png | 05:55 | c618b706133b079ae73d06d89cb104a8b35bc823d3850935fac433e0e4da811a |
| UNArmor_Female_east.png | 05:29 | c536e428edc31ec18ea43d47babe3245a73614cdfd611298f69daa71686c9f29 |
| UNArmor_Thin_south.png | 05:39 | 1ce71588036768af651f730fdf90ca940d5a7b80548bac7d5641eb1ba2650012 |
| UNArmor_Thin_north.png | 06:04 | 43c2a0b6f2b883db54ece3862224c44e39e1e2b6c6c713a7873f798c1ea95685 |
| UNArmor_Thin_east.png | 06:08 | ca79e7f9337834be9c23b88fe20c2776b3152cf57e8d452a838847d022e5aa90 |
| UNArmor_Hulk_south.png | 05:10 | 66a93d3f140cee75a6d8d177576203d859a96cd9744850da68ea32d42616aae1 |
| UNArmor_Hulk_north.png | 04:30 | bfdaae5dc802249a250ac3b86d5a51e8cc04c8101715d16bd6d52d434dde4d82 |
| UNArmor_Hulk_east.png | 04:58 | ae0c5659a3ec5749f116b98b749233e7ca6a076301f1d662ab08d564069f559d |
| UNArmor_Fat_south.png | 06:00 | f5ffa029670c8aa35bd2ddcedbad1e3506bf1f963350dc8fc5899318b4d9f998 |
| UNArmor_Fat_north.png | 05:51 | bb516edc4d30e0ded81a93427f5e640263c2eebde1a19d82de3d39af39b7f15a |
| UNArmor_Fat_east.png | 05:43 | 2db969a3575de3b9fefe8fb86b5d5739fd4191b99efd6e16b27fd37385fed808 |
