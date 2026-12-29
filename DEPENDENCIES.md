# A versenyjelenet külső fájljai

Az alábbi útvonalak az eredeti Unity-projektben szerepelnek. Ha rendelkezel az eredeti fájlokkal, másold be őket a saját munkapéldányodba a hozzájuk tartozó `.meta` fájlokkal együtt. Az azonosítók a Unity hivatkozásainak ellenőrzésére szolgálnak.

| Fájl | Unity GUID | Szerep |
| --- | --- | --- |
| `Assets/car_materials/Car3.fbx` | `1347e6b91c670944390a3157306cb9de` | Játékos autója |
| `Assets/speedometer/Arrow.png` | `2e9a279fa3113a74e95ccb0d0f23e6f7` | Mutató |
| `Assets/CartoonTracksPack1/Track1/Meshes/Track_Meshes/OvalModular/Speedometer.png` | `b22d65c7bcbb211478fff821ff40b53d` | Műszerszámlap |
| `Assets/Scenes/Smoke.png` | `bf892b3e5fbf1e8439f16d7ba13d277c` | Kerékfüst |
| `Assets/Scenes/letöltés.png` | `c15dc4465e5dcf240953225010749670` | Rajtvonal |
| `Assets/music/Véres Aszfalt.mp3` | `f0c7c1f13d760874697dcd70f02027e3` | Háttérzene |

A motorhangcsomagból az `idle.wav`, `low_on.wav`, `med_on.wav` és `high_on.wav` fájlok kellenek. Az `EngineSoundManager` mind a hat autón ezeket használja. A jelenetben a pálya elemei az `oval_mod_*` és `oval_complete_colliders` prefabokra hivatkoznak. Az ellenfelek az ARCADE csomag színváltozatait használják.

Ha a csomagok más verzióját használod, a Unity Inspectorban ellenőrizd a hiányzó hivatkozásokat. Az eredeti projektben a pálya fájlneve `complete_track_demo.unity`, a tárolóban a szerkesztett változat `Assets/Scenes/Race.unity`.
