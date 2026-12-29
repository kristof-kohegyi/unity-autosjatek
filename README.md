# Unity-alapú autóversenyjáték

Szakdolgozati projekt Unity 2022.3.34f1 verzióhoz. A játékos öt gépi ellenféllel versenyez egy ovális pályán. Az ellenfelek egyedi gyorsulással, fékerővel és kanyarsebességgel követik az útvonalat. Az egyenesekben szabad helyet keresnek az előzéshez.

## A projekt megnyitása

1. Klónozd a tárolót, vagy töltsd le a GitHub **Code → Download ZIP** menüjéből, és csomagold ki.
2. A Unity Hubban add hozzá az `Assets`, `Packages` és `ProjectSettings` mappákat tartalmazó könyvtárat. Nyisd meg a **2022.3.34f1** szerkesztővel, és várd meg a csomagok betöltését.
3. Az első megnyitáskor importáld a TextMesh Pro alapfájljait a **Window → TextMeshPro → Import TMP Essential Resources** menüben.
4. A teljes játékhoz importáld az alábbi külső csomagokat, majd nyisd meg az `Assets/Scenes/Race.unity` jelenetet. Ellenőrizd az autómodellek, a pálya és a hangok hivatkozásait a Play mód előtt.

## Külső függőségek

A nyilvános tároló a játék C#-kódját, a versenyjelenetet, a beállításokat és a saját animációkat tartalmazza. A külső modelleket, textúrákat és hangfájlokat külön kell beszerezni. A teljes játékhoz az eredeti csomagokkal egyező Unity-azonosítók szükségesek.

- [Cartoon Race Track – Oval](https://assetstore.unity.com/packages/3d/environments/roadways/cartoon-race-track-oval-175061) a pályához és az ütközési felületekhez.
- [ARCADE: FREE Racing Car](https://assetstore.unity.com/packages/3d/vehicles/land/arcade-free-racing-car-161085) az ellenfelekhez.
- [Race Car package](https://assetstore.unity.com/packages/3d/vehicles/race-car-package-141690) a játékos autójának eredeti modellcsomagja.
- [i6 German – Free Engine Sound Pack](https://assetstore.unity.com/packages/audio/sound-fx/transportation/i6-german-free-engine-sound-pack-106037) a négy motorhanghoz.

Az eredeti projektben a játékos egy külön `Car3.fbx` modellt használ. Az eredeti modell nélkül a játékos autóját és a négy kerékmodelljét kézzel kell összekötni a `CarController` mezőivel. A sebességmérő képe, a mutató, a füst és a rajtvonal textúrája, valamint a háttérzene külön helyi fájl. A hozzájuk tartozó helyeket a [függőségek listája](DEPENDENCIES.md) tartalmazza. A háttérzene opcionális.

## Irányítás

| Billentyű | Művelet |
| --- | --- |
| W | Gyorsítás |
| S | Fékezés, majd hátramenet |
| A / D | Kormányzás |
| P | Szünet vagy folytatás |

A verseny a visszaszámlálás után indul. A körszámláló három ellenőrzőpont után fogadja el a célvonal átlépését.

## Kód

Az [Assets/Scripts](Assets/Scripts) mappában a `GameManager` kezeli a verseny állapotát, az `OpponentCarController` az ellenfelek útvonalkövetését és előzéseit, a `WheelHandler` a kerékmozgást és a füstöt. A `RepositionCar` a felborult autót korábbi stabil helyzetbe állítja vissza.
