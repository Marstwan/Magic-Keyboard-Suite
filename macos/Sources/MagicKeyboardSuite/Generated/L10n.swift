// Archivo generado por shared/tools/generate.py. NO EDITAR: cambia shared/ y vuelve a generar.
import Foundation

enum L10n {
    static let supported = "ca,es,en".split(separator: ",").map(String.init)
    /// Idioma forzado por el usuario ("ca", "es", "en"), o nil para usar el idioma del sistema.
    static var overrideLanguage: String? = nil
    /// Idioma detectado del sistema (fallback internacional a inglés si no es ca/es/en).
    static let systemLanguage: String = {
        for pref in Locale.preferredLanguages {
            let code = String(pref.prefix(2)).lowercased()
            if supported.contains(code) { return code }
        }
        return "en"
    }()
    /// Idioma activo.
    static var language: String {
        if let over = overrideLanguage, supported.contains(over) { return over }
        return systemLanguage
    }

    private static let tables: [String: [String: String]] = [
        "ca": [
            "app.name": "Magic Keyboard Suite",
            "app.version": "Versió {0}",
            "nav.bluetooth": "Teclats Bluetooth",
            "nav.layout": "Disposició i idioma",
            "nav.shortcuts": "Dreceres i multimèdia",
            "nav.guide": "Guia Mac ↔ Windows",
            "footer.engineActive": "Motor actiu",
            "footer.engineInactive": "Motor aturat",
            "footer.currentLayout": "Disposició: {0}",
            "bt.title": "Teclats Bluetooth",
            "bt.subtitle": "Connecta el teu teclat a aquest Mac o allibera'l per utilitzar-lo a Windows",
            "bt.refresh": "Actualitzar",
            "bt.scan": "Cercar teclat proper",
            "bt.scanning": "Cercant…",
            "bt.empty.title": "No s'ha trobat cap teclat",
            "bt.empty.body": "Apaga i encén l'interruptor del teclat i prem «Cercar teclat proper», o amplia el filtre de sota.",
            "bt.mac": "MAC {0}",
            "bt.appleKeyboard": "Teclat Apple",
            "bt.battery": "{0}%",
            "bt.filter.title": "Dispositius mostrats",
            "bt.filter.subtitle": "Tria quins dispositius Bluetooth apareixen a la llista",
            "bt.filter.apple": "Només teclats Apple",
            "bt.filter.keyboards": "Tots els teclats",
            "bt.filter.all": "Tots els dispositius",
            "state.connected": "Connectat a aquest Mac",
            "state.paired": "Aparellat · desconnectat",
            "state.released": "Alliberat per a Windows",
            "state.nearby": "Visible a prop",
            "action.connect": "Connectar en aquest Mac",
            "action.release": "Alliberar per a Windows",
            "action.disconnect": "Desconnectar",
            "status.idle.title": "Canvia d'equip en un clic",
            "status.idle.body": "Prem «Alliberar per a Windows» per endur-te el teclat al PC. Per tornar, apaga i encén el teclat i prem «Connectar en aquest Mac».",
            "status.releasing.title": "Alliberant «{0}»…",
            "status.releasing.body": "Tancant la connexió i oblidant l'aparellament en aquest equip.",
            "status.released.title": "«{0}» alliberat",
            "status.released.body": "Apaga i encén el teclat i prem «Connectar en aquest PC» a l'app de Windows.",
            "status.disconnecting.title": "Desconnectant «{0}»…",
            "status.disconnected.title": "«{0}» desconnectat",
            "status.disconnected.body": "Segueix aparellat, però no està connectat.",
            "status.connecting.title": "Connectant «{0}»…",
            "status.connecting.body": "Assegura't d'haver apagat i encès l'interruptor del teclat.",
            "status.connected.title": "«{0}» connectat",
            "status.connected.body": "El teclat està a punt per utilitzar-se.",
            "status.pairing.pin": "Escriu {0} al teclat i prem Retorn.",
            "status.pairing.failed.title": "No s'ha pogut aparellar «{0}»",
            "status.pairing.failed.body": "Obrint la configuració de Bluetooth del sistema per acabar l'aparellament.",
            "status.scanning.title": "Cercant teclats propers…",
            "status.scanning.body": "Apaga i torna a encendre el teclat perquè sigui visible.",
            "status.scanDone.title": "Cerca completada",
            "status.scanDone.body": "S'ha actualitzat la llista de teclats.",
            "status.notFound.title": "No s'ha trobat el dispositiu {0}",
            "status.error.title": "Alguna cosa ha fallat",
            "layout.title": "Disposició i idioma",
            "layout.subtitle": "Disposició oficial d'Apple perquè cada tecla coincideixi amb el que hi té imprès",
            "layout.active.title": "Disposició d'Apple",
            "layout.active.subtitle": "Disposició activa a macOS: {0}",
            "layout.drivers.title": "Drivers oficials d'Apple (Boot Camp)",
            "layout.drivers.installed": "Instal·lats al sistema (17 disposicions oficials d'Apple a punt per utilitzar)",
            "layout.drivers.missing": "No estan instal·lats. Baixa el paquet Boot Camp d'Apple i selecciona la carpeta extreta o el fitxer .zip: l'app cercarà sola els fitxers que necessita.",
            "layout.drivers.badgeInstalled": "Instal·lats",
            "layout.drivers.badgeMissing": "Pendent",
            "layout.drivers.selectFolder": "Triar carpeta…",
            "layout.drivers.selectZip": "Triar .zip…",
            "layout.drivers.uninstall": "Desinstal·lar…",
            "layout.drivers.uninstallConfirmTitle": "Desinstal·lar les disposicions oficials d'Apple?",
            "layout.drivers.uninstallConfirmBody": "S'eliminaran de Windows les 17 llibreries de teclat Boot Camp d'Apple (*A.dll) i les seves entrades del registre, tornant a la disposició estàndard. Podràs tornar-les a instal·lar en qualsevol moment des d'un paquet Boot Camp.",
            "layout.drivers.uninstalling": "Eliminant les disposicions Boot Camp d'Apple…",
            "layout.drivers.uninstallSuccess": "S'han eliminat {0} disposició(ns) de teclat d'Apple.",
            "layout.drivers.uninstallSuccessReboot": "S'han eliminat {0} disposició(ns) de teclat d'Apple. Reinicia Windows per esborrar les DLL bloquejades que estaven en ús.",
            "layout.drivers.uninstallError": "No s'han pogut desinstal·lar les disposicions d'Apple (permís UAC cancel·lat o error d'accés).",
            "layout.drivers.installing": "Cercant i instal·lant les disposicions d'Apple…",
            "layout.drivers.success": "S'han instal·lat correctament {0} disposicions oficials d'Apple.",
            "layout.drivers.notFound": "No s'ha trobat BootCamp.msi ni els drivers de teclat (*A.dll) a la ruta seleccionada.",
            "layout.drivers.invalidSignature": "S'han rebutjat els fitxers perquè la seva signatura digital Authenticode d'Apple/Microsoft no és vàlida.",
            "layout.drivers.installError": "No s'ha pogut completar la instal·lació de les disposicions d'Apple (permís UAC cancel·lat o error d'accés).",
            "layout.iso.title": "Tecles ISO [º ª \\] i [< >]",
            "layout.iso.subtitle": "[º ª \\] al costat de l'1 i [< >] al costat de Majúscules esquerre, igual a macOS i a Windows",
            "layout.option.title": "Option (⌥) esquerra per a símbols (@ # € [ ] { } \\ | ~)",
            "layout.option.subtitle": "Escriu els símbols de la mateixa manera a macOS i a Windows",
            "layout.appleOnly.title": "Aplicar només a teclats Apple",
            "layout.appleOnly.subtitle": "Si connectes un altre teclat alhora, aquell manté el comportament estàndard",
            "layout.remember.title": "Recordar teclats alliberats",
            "layout.remember.subtitle": "Desa els teclats alliberats per tornar-los a connectar en un clic",
            "layout.appLanguage.title": "Idioma de l'aplicació",
            "layout.appLanguage.subtitle": "Tria l'idioma de la interfície (Català, Español o English)",
            "layout.appLanguage.auto": "Automàtic (del sistema)",
            "layout.appLanguage.ca": "Català",
            "layout.appLanguage.es": "Español",
            "layout.appLanguage.en": "English",
            "layout.native": "Nadiu a macOS",
            "shortcuts.title": "Dreceres i multimèdia",
            "shortcuts.subtitle": "Command (⌘), Supr, Inici/Fi i accés als ajustos de tecles de funció",
            "shortcuts.modifiers.title": "Command (⌘) i Control (⌃)",
            "shortcuts.modifiers.subtitle": "⌘+C/V/X/Z/A/S/F/T/W, ⌘+Tab per canviar d'app, ⌘+Q per tancar i ⌘+Espai per cercar",
            "shortcuts.modifiers.mac": "Mode Mac (recomanat)",
            "shortcuts.modifiers.swap": "Intercanvi total (⌘ ↔ Ctrl)",
            "shortcuts.modifiers.windows": "Estàndard de Windows (⌘ = Win)",
            "shortcuts.modifiers.macNative": "Nadiu de macOS",
            "shortcuts.modifiers.macCustom": "Personalitzar a Configuració…",
            "shortcuts.nav.title": "Supr i navegació amb ⌘ + fletxes",
            "shortcuts.nav.subtitle": "Fn + Retrocés = Supr  •  ⌘ + ←/→ = Inici/Fi  •  ⌘ + ↑/↓ = RePàg/AvPàg",
            "shortcuts.media.title": "Tecles de funció (F1–F12) i configuració del teclat",
            "shortcuts.media.subtitle": "El comportament de la fila superior depèn del model de teclat i de l'opció «Utilitzar F1, F2, etc. com a tecles de funció estàndard» a Configuració del Sistema",
            "shortcuts.rightOptionFn.title": "Utilitzar Option (⌥) dret com a tecla Fn",
            "shortcuts.rightOptionFn.subtitle": "Windows no permet llegir la tecla Fn física del Magic Keyboard sense un driver de nucli. Activa-ho per utilitzar Option (⌥) dret com a Fn (Supr, Inici/Fi i F1–F12); els símbols continuen disponibles amb Option esquerre",
            "shortcuts.openKeyboardSettings": "Obrir configuració del teclat…",
            "shortcuts.fnDriver.title": "Tecla Fn física i driver de teclat Boot Camp",
            "shortcuts.fnDriver.badgeActive": "Actiu · {0}",
            "shortcuts.fnDriver.badgeInstalled": "Instal·lat",
            "shortcuts.fnDriver.badgeUserMode": "Mode usuari",
            "shortcuts.fnDriver.active": "Driver oficial d'Apple actiu ({0}). La tecla Fn física controla F1/F2 (brillantor), F7–F12 i Supr en sincronització automàtica amb els teus ajustos.",
            "shortcuts.fnDriver.installed": "El driver WHQL de Boot Camp està instal·lat a Windows i s'activarà automàticament quan connectis un teclat Apple compatible.",
            "shortcuts.fnDriver.userMode": "Funcionant 100 % en mode usuari (USB i Bluetooth a tots els models). Opcional a Windows x64: per activar la tecla Fn física als Magic Keyboard A1644 / A1843, tria una carpeta Boot Camp 6.x baixada a Windows amb Brigadier (brigadier.exe --model iMacPro1,1) o l'Assistent Boot Camp; els models Touch ID / USB-C (2021+) continuen en mode usuari.",
            "shortcuts.fnDriver.arm64Notice": "A Windows ARM64 s'utilitza el motor universal en mode usuari (els drivers de nucli Boot Camp d'Apple només existeixen per a x64). Activa «Utilitzar Option (⌥) dret com a tecla Fn» a dalt si necessites Fn.",
            "shortcuts.fnDriver.installing": "Verificant la signatura WHQL i instal·lant el driver oficial de teclat Boot Camp…",
            "shortcuts.fnDriver.success": "S'ha instal·lat i sincronitzat correctament el driver oficial de teclat Boot Camp ({0} paquet(s)).",
            "shortcuts.fnDriver.successReboot": "Driver oficial de teclat Boot Camp instal·lat ({0} paquet(s)). Reinicia Windows per activar la tecla Fn física si el teclat ja estava connectat.",
            "shortcuts.fnDriver.notFound": "No s'han trobat Keymagic2.inf ni Keymagic64.inf a la ruta seleccionada. Nota: el .zip antic de Boot Camp 5.1 d'Apple no inclou Keymagic2.inf (per a A1644 / A1843) — baixa Boot Camp 6.x amb Brigadier (brigadier.exe --model iMacPro1,1) i selecciona aquella carpeta.",
            "shortcuts.fnDriver.invalidSignature": "S'han rebutjat els fitxers del driver perquè la signatura del catàleg WHQL o el binari x64 no ha passat la verificació.",
            "shortcuts.fnDriver.unsupportedArch": "Els drivers de nucli Boot Camp d'Apple només són compatibles amb Windows x64 (no disponibles a ARM64).",
            "shortcuts.fnDriver.installError": "No s'ha pogut completar la instal·lació del driver Boot Camp (permís UAC cancel·lat o error de pnputil).",
            "shortcuts.fnDriver.uninstall": "Desinstal·lar driver…",
            "shortcuts.fnDriver.uninstallConfirmTitle": "Desinstal·lar el driver Fn de Boot Camp?",
            "shortcuts.fnDriver.uninstallConfirmBody": "S'eliminaran del Driver Store de Windows els paquets de teclat Boot Camp d'Apple (KeyMagic2 / KeyMagic) i el Magic Keyboard tornarà al 100 % en mode usuari. Pot ser necessari reiniciar Windows si un teclat està utilitzant el driver ara mateix.",
            "shortcuts.fnDriver.uninstalling": "Desinstal·lant el driver de teclat Boot Camp de Windows…",
            "shortcuts.fnDriver.uninstallSuccess": "S'ha desinstal·lat el driver de teclat Boot Camp ({0} paquet(s)). Funcionant en mode usuari.",
            "shortcuts.fnDriver.uninstallSuccessReboot": "Driver de teclat Boot Camp eliminat ({0} paquet(s)). Reinicia Windows per descarregar el driver de nucli actiu.",
            "shortcuts.fnDriver.uninstallNotFound": "No s'ha trobat cap driver de nucli Boot Camp instal·lat per eliminar.",
            "shortcuts.fnDriver.uninstallError": "No s'ha pogut desinstal·lar el driver de teclat Boot Camp (permís UAC cancel·lat o error de pnputil).",
            "guide.title": "Guia Mac ↔ Windows",
            "guide.subtitle": "Com passar el teclat d'un equip a un altre i mapa ràpid de símbols",
            "guide.toWindows.title": "Del Mac a Windows",
            "guide.toWindows.1": "Al Mac, obre Magic Keyboard Suite i prem «Alliberar per a Windows» al teu teclat.",
            "guide.toWindows.2": "Apaga l'interruptor del teclat, espera 2 segons i torna'l a encendre.",
            "guide.toWindows.3": "A Windows, obre Magic Keyboard Suite i prem «Connectar en aquest PC».",
            "guide.toMac.title": "De Windows al Mac",
            "guide.toMac.1": "A Windows, obre Magic Keyboard Suite i prem «Alliberar per al Mac» al teu teclat.",
            "guide.toMac.2": "Apaga l'interruptor del teclat, espera 2 segons i torna'l a encendre.",
            "guide.toMac.3": "Al Mac, obre Magic Keyboard Suite i prem «Connectar en aquest Mac».",
            "guide.symbols.title": "Mapa de símbols (Espanyol / Català ISO d'Apple)",
            "guide.symbols.1": "Option (⌥) + 2 = @    •    Option (⌥) + 3 = #    •    Option (⌥) + E = €    •    Option (⌥) + 1 = |",
            "guide.symbols.2": "Option (⌥) + º = \\    •    Option (⌥) + ` = [    •    Option (⌥) + + = ]    •    Option (⌥) + ´ = {",
            "guide.symbols.3": "Option (⌥) + Ç = }    •    Option (⌥) + Ñ = ~    •    Majúscules + 3 = · (punt volat)",
            "dialog.cancel": "Cancel·lar",
            "uninstall.title": "Desinstal·lar Magic Keyboard Suite",
            "uninstall.subtitle": "Mou l'app a la Paperera i n'esborra la configuració",
            "uninstall.button": "Desinstal·lar…",
            "uninstall.confirm.title": "Vols desinstal·lar Magic Keyboard Suite?",
            "uninstall.confirm.message": "Això mourà Magic Keyboard Suite a la Paperera, n'esborrarà la configuració desada i tancarà l'app.",
            "uninstall.confirm.action": "Desinstal·lar",
            "uninstall.confirm.cancel": "Cancel·lar",
            "uninstall.error.message": "No s'ha pogut iniciar el desinstal·lador. Pots desinstal·lar Magic Keyboard Suite des de Configuració de Windows > Aplicacions.",
            "toggle.on": "Activat",
            "toggle.off": "Desactivat",
            "tray.open": "Obrir Magic Keyboard Suite",
            "tray.keyboards": "Teclats",
            "tray.noKeyboards": "Cap teclat",
            "tray.launchAtLogin": "Obrir en iniciar sessió",
            "tray.quit": "Sortir",
            "onboarding.setup.badge": "Configuració inicial",
            "onboarding.setup.title": "Benvingut a Magic Keyboard Suite",
            "onboarding.setup.subtitle": "Tria l'idioma de l'aplicació abans de continuar.",
            "onboarding.nextButton": "Continuar →",
            "onboarding.backButton": "← Enrere",
            "onboarding.badge": "Guia d'inici ràpid",
            "onboarding.title": "Com funciona Magic Keyboard Suite",
            "onboarding.subtitle": "Com utilitzar l'aplicació i treure tot el partit al teu Magic Keyboard a macOS i Windows",
            "onboarding.step1.title": "1. Canvia el teclat entre Mac i Windows en un clic",
            "onboarding.step1.body": "El Magic Keyboard només desa un aparellament Bluetooth actiu alhora. Abans d'endur-te'l a l'altre equip, prem «Alliberar» a la seva targeta, apaga i encén l'interruptor físic del teclat i prem «Connectar» a l'altre ordinador.",
            "onboarding.step2.title": "2. Cada tecla coincideix amb el que hi té imprès",
            "onboarding.step2.body": "La disposició oficial d'Apple i la correcció ISO col·loquen [º ª \\] al costat de l'1 i [< >] al costat de Majúscules esquerre. A més, Option (⌥) esquerra escriu @ # € [ ] { } \\ | ~ exactament igual en tots dos sistemes.",
            "onboarding.step3.title": "3. Les teves dreceres de Mac funcionen igual en tots dos equips",
            "onboarding.step3.body": "Utilitza Command (⌘) + C/V/X/Z/A/S/F/T/W, ⌘ + Tab per canviar d'aplicació, Fn + Retrocés per a Supr (esborrar cap endavant), ⌘ + fletxes per a Inici/Fi i F7–F12 com a controls multimèdia.",
            "onboarding.reopenHint": "Pots tornar a veure aquesta guia quan vulguis des del botó «Veure guia de benvinguda» a la pestanya Guia.",
            "onboarding.startButton": "Començar a utilitzar Magic Keyboard Suite",
            "onboarding.reopenButton": "Veure guia de benvinguda…",
        ],
        "es": [
            "app.name": "Magic Keyboard Suite",
            "app.version": "Versión {0}",
            "nav.bluetooth": "Teclados Bluetooth",
            "nav.layout": "Disposición e idioma",
            "nav.shortcuts": "Atajos y multimedia",
            "nav.guide": "Guía Mac ↔ Windows",
            "footer.engineActive": "Motor activo",
            "footer.engineInactive": "Motor detenido",
            "footer.currentLayout": "Disposición: {0}",
            "bt.title": "Teclados Bluetooth",
            "bt.subtitle": "Conecta tu teclado a este Mac o libéralo para usarlo en Windows",
            "bt.refresh": "Actualizar",
            "bt.scan": "Buscar teclado cercano",
            "bt.scanning": "Buscando…",
            "bt.empty.title": "No se ha encontrado ningún teclado",
            "bt.empty.body": "Apaga y enciende el interruptor del teclado y pulsa «Buscar teclado cercano», o amplía el filtro de abajo.",
            "bt.mac": "MAC {0}",
            "bt.appleKeyboard": "Teclado Apple",
            "bt.battery": "{0}%",
            "bt.filter.title": "Dispositivos mostrados",
            "bt.filter.subtitle": "Elige qué dispositivos Bluetooth aparecen en la lista",
            "bt.filter.apple": "Solo teclados Apple",
            "bt.filter.keyboards": "Todos los teclados",
            "bt.filter.all": "Todos los dispositivos",
            "state.connected": "Conectado a este Mac",
            "state.paired": "Emparejado · desconectado",
            "state.released": "Liberado para Windows",
            "state.nearby": "Visible cerca",
            "action.connect": "Conectar en este Mac",
            "action.release": "Liberar para Windows",
            "action.disconnect": "Desconectar",
            "status.idle.title": "Cambia de equipo en un clic",
            "status.idle.body": "Pulsa «Liberar para Windows» para llevarte el teclado al PC. Para volver, apaga y enciende el teclado y pulsa «Conectar en este Mac».",
            "status.releasing.title": "Liberando «{0}»…",
            "status.releasing.body": "Cerrando la conexión y olvidando el emparejamiento en este equipo.",
            "status.released.title": "«{0}» liberado",
            "status.released.body": "Apaga y enciende el teclado y pulsa «Conectar en este PC» en la app de Windows.",
            "status.disconnecting.title": "Desconectando «{0}»…",
            "status.disconnected.title": "«{0}» desconectado",
            "status.disconnected.body": "Sigue emparejado, pero no está conectado.",
            "status.connecting.title": "Conectando «{0}»…",
            "status.connecting.body": "Asegúrate de haber apagado y encendido el interruptor del teclado.",
            "status.connected.title": "«{0}» conectado",
            "status.connected.body": "El teclado está listo para usar.",
            "status.pairing.pin": "Escribe {0} en el teclado y pulsa Intro.",
            "status.pairing.failed.title": "No se ha podido emparejar «{0}»",
            "status.pairing.failed.body": "Abriendo los ajustes de Bluetooth del sistema para terminar el emparejamiento.",
            "status.scanning.title": "Buscando teclados cercanos…",
            "status.scanning.body": "Apaga y vuelve a encender el teclado para que sea visible.",
            "status.scanDone.title": "Búsqueda completada",
            "status.scanDone.body": "Se ha actualizado la lista de teclados.",
            "status.notFound.title": "No se ha encontrado el dispositivo {0}",
            "status.error.title": "Algo ha fallado",
            "layout.title": "Disposición e idioma",
            "layout.subtitle": "Disposición oficial de Apple para que cada tecla coincida con lo que tiene impreso",
            "layout.active.title": "Disposición de Apple",
            "layout.active.subtitle": "Disposición activa en macOS: {0}",
            "layout.drivers.title": "Drivers oficiales de Apple (Boot Camp)",
            "layout.drivers.installed": "Instalados en el sistema (17 disposiciones oficiales de Apple listas para usar)",
            "layout.drivers.missing": "No están instalados. Descarga el paquete Boot Camp de Apple y selecciona la carpeta extraída o el archivo .zip: la app buscará sola los archivos que necesita.",
            "layout.drivers.badgeInstalled": "Instalados",
            "layout.drivers.badgeMissing": "Pendiente",
            "layout.drivers.selectFolder": "Elegir carpeta…",
            "layout.drivers.selectZip": "Elegir .zip…",
            "layout.drivers.uninstall": "Desinstalar…",
            "layout.drivers.uninstallConfirmTitle": "¿Desinstalar las disposiciones oficiales de Apple?",
            "layout.drivers.uninstallConfirmBody": "Se eliminarán de Windows las 17 librerías de teclado Boot Camp de Apple (*A.dll) y sus claves del registro, volviendo a la disposición estándar. Podrás volver a instalarlas en cualquier momento desde un paquete Boot Camp.",
            "layout.drivers.uninstalling": "Eliminando las disposiciones Boot Camp de Apple…",
            "layout.drivers.uninstallSuccess": "Se han eliminado {0} disposición(es) de teclado de Apple.",
            "layout.drivers.uninstallSuccessReboot": "Se han eliminado {0} disposición(es) de teclado de Apple. Reinicia Windows para borrar las DLL bloqueadas que estaban en uso.",
            "layout.drivers.uninstallError": "No se pudieron desinstalar las disposiciones de Apple (permiso UAC cancelado o error de acceso).",
            "layout.drivers.installing": "Buscando e instalando las disposiciones de Apple…",
            "layout.drivers.success": "Se han instalado correctamente {0} disposiciones oficiales de Apple.",
            "layout.drivers.notFound": "No se ha encontrado BootCamp.msi ni los drivers de teclado (*A.dll) en la ruta seleccionada.",
            "layout.drivers.invalidSignature": "Se han rechazado los archivos porque su firma digital Authenticode de Apple/Microsoft no es válida.",
            "layout.drivers.installError": "No se pudo completar la instalación de las disposiciones de Apple (permiso UAC cancelado o error de acceso).",
            "layout.iso.title": "Teclas ISO [º ª \\] y [< >]",
            "layout.iso.subtitle": "[º ª \\] junto al 1 y [< >] junto al Mayús izquierdo, igual en macOS y en Windows",
            "layout.option.title": "Option (⌥) izquierda para símbolos (@ # € [ ] { } \\ | ~)",
            "layout.option.subtitle": "Escribe los símbolos de la misma forma en macOS y en Windows",
            "layout.appleOnly.title": "Aplicar solo a teclados Apple",
            "layout.appleOnly.subtitle": "Si conectas otro teclado a la vez, ese mantiene el comportamiento estándar",
            "layout.remember.title": "Recordar teclados liberados",
            "layout.remember.subtitle": "Guarda los teclados liberados para reconectarlos en un clic al volver",
            "layout.appLanguage.title": "Idioma de la aplicación",
            "layout.appLanguage.subtitle": "Elige el idioma de la interfaz (Català, Español o English)",
            "layout.appLanguage.auto": "Automático (del sistema)",
            "layout.appLanguage.ca": "Català",
            "layout.appLanguage.es": "Español",
            "layout.appLanguage.en": "English",
            "layout.native": "Nativo en macOS",
            "shortcuts.title": "Atajos y multimedia",
            "shortcuts.subtitle": "Command (⌘), Supr, Inicio/Fin y acceso a los ajustes de teclas de función",
            "shortcuts.modifiers.title": "Command (⌘) y Control (⌃)",
            "shortcuts.modifiers.subtitle": "⌘+C/V/X/Z/A/S/F/T/W, ⌘+Tab para cambiar de app, ⌘+Q para cerrar y ⌘+Espacio para buscar",
            "shortcuts.modifiers.mac": "Modo Mac (recomendado)",
            "shortcuts.modifiers.swap": "Intercambio total (⌘ ↔ Ctrl)",
            "shortcuts.modifiers.windows": "Estándar de Windows (⌘ = Win)",
            "shortcuts.modifiers.macNative": "Nativo de macOS",
            "shortcuts.modifiers.macCustom": "Personalizar en Ajustes…",
            "shortcuts.nav.title": "Supr y navegación con ⌘ + flechas",
            "shortcuts.nav.subtitle": "Fn + Retroceso = Supr  •  ⌘ + ←/→ = Inicio/Fin  •  ⌘ + ↑/↓ = RePág/AvPág",
            "shortcuts.media.title": "Teclas de función (F1–F12) y ajustes del teclado",
            "shortcuts.media.subtitle": "El comportamiento de la fila superior depende del modelo de teclado y de la opción «Usar F1, F2, etc. como teclas de función estándar» en Ajustes del Sistema",
            "shortcuts.rightOptionFn.title": "Usar Option (⌥) derecho como tecla Fn",
            "shortcuts.rightOptionFn.subtitle": "Windows no permite leer la tecla Fn física del Magic Keyboard sin un driver de kernel. Actívalo para usar Option (⌥) derecho como Fn (Supr, Inicio/Fin y F1–F12); los símbolos siguen disponibles con Option izquierdo",
            "shortcuts.openKeyboardSettings": "Abrir ajustes de teclado…",
            "shortcuts.fnDriver.title": "Tecla Fn física y driver de teclado Boot Camp",
            "shortcuts.fnDriver.badgeActive": "Activo · {0}",
            "shortcuts.fnDriver.badgeInstalled": "Instalado",
            "shortcuts.fnDriver.badgeUserMode": "Modo usuario",
            "shortcuts.fnDriver.active": "Driver oficial de Apple activo ({0}). La tecla Fn física controla F1/F2 (brillo), F7–F12 y Supr en sincronía automática con tus ajustes.",
            "shortcuts.fnDriver.installed": "El driver WHQL de Boot Camp está instalado en Windows y listo para usarse en cuanto conectes un modelo Apple compatible.",
            "shortcuts.fnDriver.userMode": "Funcionando 100 % en modo usuario (USB y Bluetooth en todos los modelos). Opcional en Windows x64: para habilitar la tecla Fn física en Magic Keyboard A1644 / A1843, elige una carpeta Boot Camp 6.x descargada en Windows con Brigadier (brigadier.exe --model iMacPro1,1) o el Asistente Boot Camp; los modelos Touch ID / USB-C (2021+) siguen en modo usuario.",
            "shortcuts.fnDriver.arm64Notice": "En Windows ARM64 se utiliza el modo usuario universal (los drivers de núcleo de Boot Camp de Apple solo existen para x64). Activa «Usar Option (⌥) derecho como tecla Fn» arriba si necesitas Fn.",
            "shortcuts.fnDriver.installing": "Verificando firma WHQL e instalando el driver oficial de teclado Boot Camp…",
            "shortcuts.fnDriver.success": "Se ha instalado y sincronizado correctamente el driver oficial de teclado Boot Camp ({0} paquete(s)).",
            "shortcuts.fnDriver.successReboot": "Driver oficial de teclado Boot Camp instalado ({0} paquete(s)). Reinicia Windows para activar la tecla Fn física si el teclado estaba conectado.",
            "shortcuts.fnDriver.notFound": "No se encontraron Keymagic2.inf ni Keymagic64.inf en la ruta seleccionada. Nota: el .zip antiguo de Boot Camp 5.1 de Apple no incluye Keymagic2.inf (para A1644 / A1843) — descarga Boot Camp 6.x con Brigadier (brigadier.exe --model iMacPro1,1) y selecciona esa carpeta.",
            "shortcuts.fnDriver.invalidSignature": "Se rechazaron los archivos del driver porque el catálogo WHQL o binario x64 no pasó la verificación digital.",
            "shortcuts.fnDriver.unsupportedArch": "Los drivers de núcleo de Boot Camp de Apple solo son compatibles con Windows x64 (no disponibles en ARM64).",
            "shortcuts.fnDriver.installError": "No se pudo completar la instalación del driver Boot Camp (permisos UAC cancelados o error de pnputil).",
            "shortcuts.fnDriver.uninstall": "Desinstalar driver…",
            "shortcuts.fnDriver.uninstallConfirmTitle": "¿Desinstalar el driver Fn de Boot Camp?",
            "shortcuts.fnDriver.uninstallConfirmBody": "Se eliminarán del Driver Store de Windows los paquetes de teclado Boot Camp de Apple (KeyMagic2 / KeyMagic) y el Magic Keyboard volverá al 100 % en modo usuario. Puede ser necesario reiniciar Windows si algún teclado está usando el driver ahora mismo.",
            "shortcuts.fnDriver.uninstalling": "Desinstalando el driver de teclado Boot Camp de Windows…",
            "shortcuts.fnDriver.uninstallSuccess": "Driver de teclado Boot Camp desinstalado ({0} paquete(s)). Funcionando en modo usuario.",
            "shortcuts.fnDriver.uninstallSuccessReboot": "Driver de teclado Boot Camp eliminado ({0} paquete(s)). Reinicia Windows para descargar el driver de kernel activo.",
            "shortcuts.fnDriver.uninstallNotFound": "No se encontró ningún driver de kernel Boot Camp instalado para eliminar.",
            "shortcuts.fnDriver.uninstallError": "No se pudo desinstalar el driver de teclado Boot Camp (permisos UAC cancelados o error de pnputil).",
            "guide.title": "Guía Mac ↔ Windows",
            "guide.subtitle": "Cómo pasar el teclado de un equipo a otro y mapa rápido de símbolos",
            "guide.toWindows.title": "Del Mac a Windows",
            "guide.toWindows.1": "En el Mac, abre Magic Keyboard Suite y pulsa «Liberar para Windows» en tu teclado.",
            "guide.toWindows.2": "Apaga el interruptor del teclado, espera 2 segundos y vuelve a encenderlo.",
            "guide.toWindows.3": "En Windows, abre Magic Keyboard Suite y pulsa «Conectar en este PC».",
            "guide.toMac.title": "De Windows al Mac",
            "guide.toMac.1": "En Windows, abre Magic Keyboard Suite y pulsa «Liberar para el Mac» en tu teclado.",
            "guide.toMac.2": "Apaga el interruptor del teclado, espera 2 segundos y vuelve a encenderlo.",
            "guide.toMac.3": "En el Mac, abre Magic Keyboard Suite y pulsa «Conectar en este Mac».",
            "guide.symbols.title": "Mapa de símbolos (Español / Català ISO de Apple)",
            "guide.symbols.1": "Option (⌥) + 2 = @    •    Option (⌥) + 3 = #    •    Option (⌥) + E = €    •    Option (⌥) + 1 = |",
            "guide.symbols.2": "Option (⌥) + º = \\    •    Option (⌥) + ` = [    •    Option (⌥) + + = ]    •    Option (⌥) + ´ = {",
            "guide.symbols.3": "Option (⌥) + Ç = }    •    Option (⌥) + Ñ = ~    •    Mayús + 3 = · (punt volat)",
            "dialog.cancel": "Cancelar",
            "uninstall.title": "Desinstalar Magic Keyboard Suite",
            "uninstall.subtitle": "Mueve la app a la Papelera y borra sus ajustes",
            "uninstall.button": "Desinstalar…",
            "uninstall.confirm.title": "¿Desinstalar Magic Keyboard Suite?",
            "uninstall.confirm.message": "Esto moverá Magic Keyboard Suite a la Papelera, borrará sus ajustes guardados y cerrará la app.",
            "uninstall.confirm.action": "Desinstalar",
            "uninstall.confirm.cancel": "Cancelar",
            "uninstall.error.message": "No se ha podido iniciar el desinstalador. Puedes desinstalar Magic Keyboard Suite desde Configuración de Windows > Aplicaciones.",
            "toggle.on": "Activado",
            "toggle.off": "Desactivado",
            "tray.open": "Abrir Magic Keyboard Suite",
            "tray.keyboards": "Teclados",
            "tray.noKeyboards": "Ningún teclado",
            "tray.launchAtLogin": "Abrir al iniciar sesión",
            "tray.quit": "Salir",
            "onboarding.setup.badge": "Configuración inicial",
            "onboarding.setup.title": "Bienvenido a Magic Keyboard Suite",
            "onboarding.setup.subtitle": "Elige el idioma de la aplicación antes de continuar.",
            "onboarding.nextButton": "Continuar →",
            "onboarding.backButton": "← Atrás",
            "onboarding.badge": "Guía de inicio rápido",
            "onboarding.title": "Cómo funciona Magic Keyboard Suite",
            "onboarding.subtitle": "Cómo usar la aplicación y sacarle todo el partido a tu Magic Keyboard en macOS y Windows",
            "onboarding.step1.title": "1. Cambia el teclado entre Mac y Windows en un clic",
            "onboarding.step1.body": "El Magic Keyboard solo guarda un emparejamiento Bluetooth activo a la vez. Antes de llevártelo al otro equipo, pulsa «Liberar» en su tarjeta, apaga y enciende el interruptor físico del teclado y pulsa «Conectar» en el otro ordenador.",
            "onboarding.step2.title": "2. Cada tecla coincide con lo que tiene impreso",
            "onboarding.step2.body": "La disposición oficial de Apple y la corrección ISO colocan [º ª \\] junto al 1 y [< >] junto al Mayús izquierdo. Además, Option (⌥) izquierda escribe @ # € [ ] { } \\ | ~ exactamente igual en ambos sistemas.",
            "onboarding.step3.title": "3. Tus atajos de Mac funcionan igual en ambos equipos",
            "onboarding.step3.body": "Usa Command (⌘) + C/V/X/Z/A/S/F/T/W, ⌘ + Tab para cambiar de aplicación, Fn + Retroceso para Supr (borrar hacia delante), ⌘ + flechas para Inicio/Fin y F7–F12 como controles multimedia.",
            "onboarding.reopenHint": "Puedes volver a ver esta guía cuando quieras desde el botón «Ver bienvenida» en la pestaña Guía.",
            "onboarding.startButton": "Empezar a usar Magic Keyboard Suite",
            "onboarding.reopenButton": "Ver guía de bienvenida…",
        ],
        "en": [
            "app.name": "Magic Keyboard Suite",
            "app.version": "Version {0}",
            "nav.bluetooth": "Bluetooth keyboards",
            "nav.layout": "Layout & language",
            "nav.shortcuts": "Shortcuts & media",
            "nav.guide": "Mac ↔ Windows guide",
            "footer.engineActive": "Engine running",
            "footer.engineInactive": "Engine stopped",
            "footer.currentLayout": "Layout: {0}",
            "bt.title": "Bluetooth keyboards",
            "bt.subtitle": "Connect your keyboard to this Mac or release it to use it on Windows",
            "bt.refresh": "Refresh",
            "bt.scan": "Find nearby keyboard",
            "bt.scanning": "Searching…",
            "bt.empty.title": "No keyboards found",
            "bt.empty.body": "Turn the keyboard off and on, then click “Find nearby keyboard”, or widen the filter below.",
            "bt.mac": "MAC {0}",
            "bt.appleKeyboard": "Apple keyboard",
            "bt.battery": "{0}%",
            "bt.filter.title": "Devices shown",
            "bt.filter.subtitle": "Choose which Bluetooth devices appear in the list",
            "bt.filter.apple": "Apple keyboards only",
            "bt.filter.keyboards": "All keyboards",
            "bt.filter.all": "All devices",
            "state.connected": "Connected to this Mac",
            "state.paired": "Paired · disconnected",
            "state.released": "Released for Windows",
            "state.nearby": "Nearby",
            "action.connect": "Connect to this Mac",
            "action.release": "Release for Windows",
            "action.disconnect": "Disconnect",
            "status.idle.title": "Switch computers in one click",
            "status.idle.body": "Click “Release for Windows” to take the keyboard to your PC. To come back, turn the keyboard off and on and click “Connect to this Mac”.",
            "status.releasing.title": "Releasing “{0}”…",
            "status.releasing.body": "Closing the connection and forgetting the pairing on this computer.",
            "status.released.title": "“{0}” released",
            "status.released.body": "Turn the keyboard off and on and click “Connect to this PC” in the Windows app.",
            "status.disconnecting.title": "Disconnecting “{0}”…",
            "status.disconnected.title": "“{0}” disconnected",
            "status.disconnected.body": "It is still paired, but not connected.",
            "status.connecting.title": "Connecting “{0}”…",
            "status.connecting.body": "Make sure you turned the keyboard off and on.",
            "status.connected.title": "“{0}” connected",
            "status.connected.body": "The keyboard is ready to use.",
            "status.pairing.pin": "Type {0} on the keyboard and press Return.",
            "status.pairing.failed.title": "Couldn't pair “{0}”",
            "status.pairing.failed.body": "Opening the system Bluetooth settings to finish pairing.",
            "status.scanning.title": "Searching for nearby keyboards…",
            "status.scanning.body": "Turn the keyboard off and on so it becomes visible.",
            "status.scanDone.title": "Search finished",
            "status.scanDone.body": "The keyboard list has been updated.",
            "status.notFound.title": "Device {0} not found",
            "status.error.title": "Something went wrong",
            "layout.title": "Layout & language",
            "layout.subtitle": "Official Apple layout so every key matches what is printed on it",
            "layout.active.title": "Apple layout",
            "layout.active.subtitle": "Active layout in macOS: {0}",
            "layout.drivers.title": "Official Apple drivers (Boot Camp)",
            "layout.drivers.installed": "Installed on this PC (17 official Apple keyboard layouts ready to use)",
            "layout.drivers.missing": "Not installed yet. Download Apple's Boot Camp package and select the extracted folder or .zip file: the app will automatically find and install the required files.",
            "layout.drivers.badgeInstalled": "Installed",
            "layout.drivers.badgeMissing": "Missing",
            "layout.drivers.selectFolder": "Select folder…",
            "layout.drivers.selectZip": "Select .zip…",
            "layout.drivers.uninstall": "Uninstall…",
            "layout.drivers.uninstallConfirmTitle": "Uninstall official Apple keyboard layouts?",
            "layout.drivers.uninstallConfirmBody": "This will remove Apple's 17 Boot Camp keyboard layout files (*A.dll) and registry entries from Windows and switch active inputs back to the standard layout. You can reinstall them anytime from a Boot Camp package.",
            "layout.drivers.uninstalling": "Removing Apple Boot Camp keyboard layouts…",
            "layout.drivers.uninstallSuccess": "Removed {0} Apple keyboard layout(s).",
            "layout.drivers.uninstallSuccessReboot": "Removed {0} Apple keyboard layout(s). Restart Windows to delete locked DLL files that were in use.",
            "layout.drivers.uninstallError": "Could not uninstall Apple keyboard layouts (UAC cancelled or access denied).",
            "layout.drivers.installing": "Finding and installing Apple keyboard layouts…",
            "layout.drivers.success": "Successfully installed {0} official Apple keyboard layouts.",
            "layout.drivers.notFound": "Could not find BootCamp.msi or keyboard driver files (*A.dll) in the selected location.",
            "layout.drivers.invalidSignature": "Files were rejected because their Apple/Microsoft Authenticode digital signature is missing or invalid.",
            "layout.drivers.installError": "Could not complete the Apple keyboard layouts installation (UAC cancelled or access error).",
            "layout.iso.title": "ISO keys [º ª \\] and [< >]",
            "layout.iso.subtitle": "[º ª \\] next to 1 and [< >] next to left Shift, the same on macOS and Windows",
            "layout.option.title": "Left Option (⌥) for symbols (@ # € [ ] { } \\ | ~)",
            "layout.option.subtitle": "Type symbols the same way on macOS and Windows",
            "layout.appleOnly.title": "Apply to Apple keyboards only",
            "layout.appleOnly.subtitle": "Other keyboards connected at the same time keep their standard behaviour",
            "layout.remember.title": "Remember released keyboards",
            "layout.remember.subtitle": "Keeps released keyboards so you can reconnect them in one click",
            "layout.appLanguage.title": "App language",
            "layout.appLanguage.subtitle": "Choose the interface language (Català, Español or English)",
            "layout.appLanguage.auto": "Automatic (system)",
            "layout.appLanguage.ca": "Català",
            "layout.appLanguage.es": "Español",
            "layout.appLanguage.en": "English",
            "layout.native": "Native on macOS",
            "shortcuts.title": "Shortcuts & media",
            "shortcuts.subtitle": "Command (⌘), Delete, Home/End and quick access to function key settings",
            "shortcuts.modifiers.title": "Command (⌘) and Control (⌃)",
            "shortcuts.modifiers.subtitle": "⌘+C/V/X/Z/A/S/F/T/W, ⌘+Tab to switch apps, ⌘+Q to quit and ⌘+Space to search",
            "shortcuts.modifiers.mac": "Mac mode (recommended)",
            "shortcuts.modifiers.swap": "Full swap (⌘ ↔ Ctrl)",
            "shortcuts.modifiers.windows": "Windows standard (⌘ = Win)",
            "shortcuts.modifiers.macNative": "macOS native",
            "shortcuts.modifiers.macCustom": "Customize in Settings…",
            "shortcuts.nav.title": "Delete and ⌘ + arrow navigation",
            "shortcuts.nav.subtitle": "Fn + Backspace = Delete  •  ⌘ + ←/→ = Home/End  •  ⌘ + ↑/↓ = Page Up/Down",
            "shortcuts.media.title": "Function keys (F1–F12) & keyboard settings",
            "shortcuts.media.subtitle": "Top-row key behavior depends on your keyboard model and the “Use F1, F2, etc. keys as standard function keys” option in System Settings",
            "shortcuts.rightOptionFn.title": "Use Right Option (⌥) as Fn key",
            "shortcuts.rightOptionFn.subtitle": "Windows blocks the Magic Keyboard's physical Fn key without a kernel driver. Enable this to use Right Option (⌥) as Fn (Delete, Home/End and F1–F12); symbols remain available via Left Option",
            "shortcuts.openKeyboardSettings": "Open keyboard settings…",
            "shortcuts.fnDriver.title": "Physical Fn key & Boot Camp keyboard driver",
            "shortcuts.fnDriver.badgeActive": "Active · {0}",
            "shortcuts.fnDriver.badgeInstalled": "Installed",
            "shortcuts.fnDriver.badgeUserMode": "User mode",
            "shortcuts.fnDriver.active": "Official Apple driver active ({0}). Physical Fn key handles F1/F2 brightness, F7–F12 media keys and Delete in automatic sync with your settings.",
            "shortcuts.fnDriver.installed": "Boot Camp WHQL keyboard driver is installed in Windows and will activate automatically when a supported Apple keyboard connects.",
            "shortcuts.fnDriver.userMode": "Running 100% in user mode (USB & Bluetooth on all models). Optional on Windows x64: for physical Fn on Magic Keyboard A1644 / A1843, select a Boot Camp 6.x folder downloaded on Windows via Brigadier (brigadier.exe --model iMacPro1,1) or Boot Camp Assistant; 2021+ Touch ID / USB-C keyboards keep running in user mode.",
            "shortcuts.fnDriver.arm64Notice": "Windows ARM64 uses the universal user-mode engine (Apple Boot Camp kernel drivers are x64-only). Enable “Use Right Option (⌥) as Fn key” above if you need an Fn key.",
            "shortcuts.fnDriver.installing": "Verifying WHQL signature and installing the official Boot Camp keyboard driver…",
            "shortcuts.fnDriver.success": "Successfully installed and synchronized the official Boot Camp keyboard driver ({0} package(s)).",
            "shortcuts.fnDriver.successReboot": "Official Boot Camp keyboard driver installed ({0} package(s)). Restart Windows to activate physical Fn if your keyboard was already connected.",
            "shortcuts.fnDriver.notFound": "Could not find Keymagic2.inf or Keymagic64.inf in the selected path. Note: Apple's older Boot Camp 5.1 .zip lacks Keymagic2.inf (for A1644 / A1843) — download Boot Camp 6.x with Brigadier (brigadier.exe --model iMacPro1,1) and pick that folder.",
            "shortcuts.fnDriver.invalidSignature": "Driver files were rejected because their WHQL catalog signature or x64 binary check failed.",
            "shortcuts.fnDriver.unsupportedArch": "Apple Boot Camp kernel drivers only support Windows x64 (not available on ARM64).",
            "shortcuts.fnDriver.installError": "Could not complete the Boot Camp driver installation (UAC cancelled or pnputil error).",
            "shortcuts.fnDriver.uninstall": "Uninstall driver…",
            "shortcuts.fnDriver.uninstallConfirmTitle": "Uninstall Boot Camp Fn keyboard driver?",
            "shortcuts.fnDriver.uninstallConfirmBody": "This removes Apple's Boot Camp keyboard driver packages (KeyMagic2 / KeyMagic) from Windows Driver Store and returns Magic Keyboard to 100% user mode. A Windows restart may be required if a keyboard is currently using the driver.",
            "shortcuts.fnDriver.uninstalling": "Uninstalling Boot Camp keyboard driver from Windows…",
            "shortcuts.fnDriver.uninstallSuccess": "Boot Camp keyboard driver uninstalled ({0} package(s)). Running in user mode.",
            "shortcuts.fnDriver.uninstallSuccessReboot": "Boot Camp keyboard driver removed ({0} package(s)). Restart Windows to unload the active kernel driver.",
            "shortcuts.fnDriver.uninstallNotFound": "No installed Boot Camp kernel keyboard driver was found to remove.",
            "shortcuts.fnDriver.uninstallError": "Could not uninstall the Boot Camp keyboard driver (UAC cancelled or pnputil error).",
            "guide.title": "Mac ↔ Windows guide",
            "guide.subtitle": "How to move the keyboard between computers, plus a quick symbol map",
            "guide.toWindows.title": "From Mac to Windows",
            "guide.toWindows.1": "On the Mac, open Magic Keyboard Suite and click “Release for Windows” on your keyboard.",
            "guide.toWindows.2": "Turn the keyboard off, wait 2 seconds and turn it back on.",
            "guide.toWindows.3": "On Windows, open Magic Keyboard Suite and click “Connect to this PC”.",
            "guide.toMac.title": "From Windows to Mac",
            "guide.toMac.1": "On Windows, open Magic Keyboard Suite and click “Release for the Mac” on your keyboard.",
            "guide.toMac.2": "Turn the keyboard off, wait 2 seconds and turn it back on.",
            "guide.toMac.3": "On the Mac, open Magic Keyboard Suite and click “Connect to this Mac”.",
            "guide.symbols.title": "Symbol map (Spanish / Catalan Apple ISO)",
            "guide.symbols.1": "Option (⌥) + 2 = @    •    Option (⌥) + 3 = #    •    Option (⌥) + E = €    •    Option (⌥) + 1 = |",
            "guide.symbols.2": "Option (⌥) + º = \\    •    Option (⌥) + ` = [    •    Option (⌥) + + = ]    •    Option (⌥) + ´ = {",
            "guide.symbols.3": "Option (⌥) + Ç = }    •    Option (⌥) + Ñ = ~    •    Shift + 3 = · (Catalan middle dot)",
            "dialog.cancel": "Cancel",
            "uninstall.title": "Uninstall Magic Keyboard Suite",
            "uninstall.subtitle": "Moves the app to the Trash and deletes its settings",
            "uninstall.button": "Uninstall…",
            "uninstall.confirm.title": "Uninstall Magic Keyboard Suite?",
            "uninstall.confirm.message": "This will move Magic Keyboard Suite to the Trash, remove its saved settings, and quit the app.",
            "uninstall.confirm.action": "Uninstall",
            "uninstall.confirm.cancel": "Cancel",
            "uninstall.error.message": "Could not launch the uninstaller. You can uninstall Magic Keyboard Suite from Windows Settings > Apps.",
            "toggle.on": "On",
            "toggle.off": "Off",
            "tray.open": "Open Magic Keyboard Suite",
            "tray.keyboards": "Keyboards",
            "tray.noKeyboards": "No keyboards",
            "tray.launchAtLogin": "Open at login",
            "tray.quit": "Quit",
            "onboarding.setup.badge": "Initial setup",
            "onboarding.setup.title": "Welcome to Magic Keyboard Suite",
            "onboarding.setup.subtitle": "Choose the application language before continuing.",
            "onboarding.nextButton": "Continue →",
            "onboarding.backButton": "← Back",
            "onboarding.badge": "Quick start guide",
            "onboarding.title": "How Magic Keyboard Suite works",
            "onboarding.subtitle": "How to use the app and get the most out of your Magic Keyboard on macOS and Windows",
            "onboarding.step1.title": "1. Switch your keyboard between Mac and Windows in one click",
            "onboarding.step1.body": "Magic Keyboard only keeps one active Bluetooth pairing at a time. Before moving to your other computer, click “Release” on its card, turn the physical switch off and on, and click “Connect” on the other computer.",
            "onboarding.step2.title": "2. Every key matches what is printed on it",
            "onboarding.step2.body": "The official Apple layout and ISO fix keep [º ª \\] next to 1 and [< >] next to left Shift. Left Option (⌥) types @ # € [ ] { } \\ | ~ the exact same way on both systems.",
            "onboarding.step3.title": "3. Your Mac shortcuts work the same on both computers",
            "onboarding.step3.body": "Use Command (⌘) + C/V/X/Z/A/S/F/T/W, ⌘ + Tab to switch apps, Fn + Backspace for Forward Delete, ⌘ + arrows for Home/End, and F7–F12 as media keys.",
            "onboarding.reopenHint": "You can reopen this guide anytime from the “View welcome guide” button in the Guide tab.",
            "onboarding.startButton": "Start using Magic Keyboard Suite",
            "onboarding.reopenButton": "View welcome guide…",
        ],
    ]

    static func t(_ key: String, _ args: CVarArg...) -> String {
        var s = tables[language]?[key] ?? tables["en"]?[key] ?? key
        for (i, a) in args.enumerated() { s = s.replacingOccurrences(of: "{\(i)}", with: "\(a)") }
        return s
    }

    static var appName: String { t("app.name") }
    static func appVersion(_ a0: CVarArg) -> String { t("app.version", a0) }
    static var navBluetooth: String { t("nav.bluetooth") }
    static var navLayout: String { t("nav.layout") }
    static var navShortcuts: String { t("nav.shortcuts") }
    static var navGuide: String { t("nav.guide") }
    static var footerEngineActive: String { t("footer.engineActive") }
    static var footerEngineInactive: String { t("footer.engineInactive") }
    static func footerCurrentLayout(_ a0: CVarArg) -> String { t("footer.currentLayout", a0) }
    static var btTitle: String { t("bt.title") }
    static var btSubtitle: String { t("bt.subtitle") }
    static var btRefresh: String { t("bt.refresh") }
    static var btScan: String { t("bt.scan") }
    static var btScanning: String { t("bt.scanning") }
    static var btEmptyTitle: String { t("bt.empty.title") }
    static var btEmptyBody: String { t("bt.empty.body") }
    static func btMac(_ a0: CVarArg) -> String { t("bt.mac", a0) }
    static var btAppleKeyboard: String { t("bt.appleKeyboard") }
    static func btBattery(_ a0: CVarArg) -> String { t("bt.battery", a0) }
    static var btFilterTitle: String { t("bt.filter.title") }
    static var btFilterSubtitle: String { t("bt.filter.subtitle") }
    static var btFilterApple: String { t("bt.filter.apple") }
    static var btFilterKeyboards: String { t("bt.filter.keyboards") }
    static var btFilterAll: String { t("bt.filter.all") }
    static var stateConnected: String { t("state.connected") }
    static var statePaired: String { t("state.paired") }
    static var stateReleased: String { t("state.released") }
    static var stateNearby: String { t("state.nearby") }
    static var actionConnect: String { t("action.connect") }
    static var actionRelease: String { t("action.release") }
    static var actionDisconnect: String { t("action.disconnect") }
    static var statusIdleTitle: String { t("status.idle.title") }
    static var statusIdleBody: String { t("status.idle.body") }
    static func statusReleasingTitle(_ a0: CVarArg) -> String { t("status.releasing.title", a0) }
    static var statusReleasingBody: String { t("status.releasing.body") }
    static func statusReleasedTitle(_ a0: CVarArg) -> String { t("status.released.title", a0) }
    static var statusReleasedBody: String { t("status.released.body") }
    static func statusDisconnectingTitle(_ a0: CVarArg) -> String { t("status.disconnecting.title", a0) }
    static func statusDisconnectedTitle(_ a0: CVarArg) -> String { t("status.disconnected.title", a0) }
    static var statusDisconnectedBody: String { t("status.disconnected.body") }
    static func statusConnectingTitle(_ a0: CVarArg) -> String { t("status.connecting.title", a0) }
    static var statusConnectingBody: String { t("status.connecting.body") }
    static func statusConnectedTitle(_ a0: CVarArg) -> String { t("status.connected.title", a0) }
    static var statusConnectedBody: String { t("status.connected.body") }
    static func statusPairingPin(_ a0: CVarArg) -> String { t("status.pairing.pin", a0) }
    static func statusPairingFailedTitle(_ a0: CVarArg) -> String { t("status.pairing.failed.title", a0) }
    static var statusPairingFailedBody: String { t("status.pairing.failed.body") }
    static var statusScanningTitle: String { t("status.scanning.title") }
    static var statusScanningBody: String { t("status.scanning.body") }
    static var statusScanDoneTitle: String { t("status.scanDone.title") }
    static var statusScanDoneBody: String { t("status.scanDone.body") }
    static func statusNotFoundTitle(_ a0: CVarArg) -> String { t("status.notFound.title", a0) }
    static var statusErrorTitle: String { t("status.error.title") }
    static var layoutTitle: String { t("layout.title") }
    static var layoutSubtitle: String { t("layout.subtitle") }
    static var layoutActiveTitle: String { t("layout.active.title") }
    static func layoutActiveSubtitle(_ a0: CVarArg) -> String { t("layout.active.subtitle", a0) }
    static var layoutDriversTitle: String { t("layout.drivers.title") }
    static var layoutDriversInstalled: String { t("layout.drivers.installed") }
    static var layoutDriversMissing: String { t("layout.drivers.missing") }
    static var layoutDriversBadgeInstalled: String { t("layout.drivers.badgeInstalled") }
    static var layoutDriversBadgeMissing: String { t("layout.drivers.badgeMissing") }
    static var layoutDriversSelectFolder: String { t("layout.drivers.selectFolder") }
    static var layoutDriversSelectZip: String { t("layout.drivers.selectZip") }
    static var layoutDriversUninstall: String { t("layout.drivers.uninstall") }
    static var layoutDriversUninstallConfirmTitle: String { t("layout.drivers.uninstallConfirmTitle") }
    static var layoutDriversUninstallConfirmBody: String { t("layout.drivers.uninstallConfirmBody") }
    static var layoutDriversUninstalling: String { t("layout.drivers.uninstalling") }
    static func layoutDriversUninstallSuccess(_ a0: CVarArg) -> String { t("layout.drivers.uninstallSuccess", a0) }
    static func layoutDriversUninstallSuccessReboot(_ a0: CVarArg) -> String { t("layout.drivers.uninstallSuccessReboot", a0) }
    static var layoutDriversUninstallError: String { t("layout.drivers.uninstallError") }
    static var layoutDriversInstalling: String { t("layout.drivers.installing") }
    static func layoutDriversSuccess(_ a0: CVarArg) -> String { t("layout.drivers.success", a0) }
    static var layoutDriversNotFound: String { t("layout.drivers.notFound") }
    static var layoutDriversInvalidSignature: String { t("layout.drivers.invalidSignature") }
    static var layoutDriversInstallError: String { t("layout.drivers.installError") }
    static var layoutIsoTitle: String { t("layout.iso.title") }
    static var layoutIsoSubtitle: String { t("layout.iso.subtitle") }
    static var layoutOptionTitle: String { t("layout.option.title") }
    static var layoutOptionSubtitle: String { t("layout.option.subtitle") }
    static var layoutAppleOnlyTitle: String { t("layout.appleOnly.title") }
    static var layoutAppleOnlySubtitle: String { t("layout.appleOnly.subtitle") }
    static var layoutRememberTitle: String { t("layout.remember.title") }
    static var layoutRememberSubtitle: String { t("layout.remember.subtitle") }
    static var layoutAppLanguageTitle: String { t("layout.appLanguage.title") }
    static var layoutAppLanguageSubtitle: String { t("layout.appLanguage.subtitle") }
    static var layoutAppLanguageAuto: String { t("layout.appLanguage.auto") }
    static var layoutAppLanguageCa: String { t("layout.appLanguage.ca") }
    static var layoutAppLanguageEs: String { t("layout.appLanguage.es") }
    static var layoutAppLanguageEn: String { t("layout.appLanguage.en") }
    static var layoutNative: String { t("layout.native") }
    static var shortcutsTitle: String { t("shortcuts.title") }
    static var shortcutsSubtitle: String { t("shortcuts.subtitle") }
    static var shortcutsModifiersTitle: String { t("shortcuts.modifiers.title") }
    static var shortcutsModifiersSubtitle: String { t("shortcuts.modifiers.subtitle") }
    static var shortcutsModifiersMac: String { t("shortcuts.modifiers.mac") }
    static var shortcutsModifiersSwap: String { t("shortcuts.modifiers.swap") }
    static var shortcutsModifiersWindows: String { t("shortcuts.modifiers.windows") }
    static var shortcutsModifiersMacNative: String { t("shortcuts.modifiers.macNative") }
    static var shortcutsModifiersMacCustom: String { t("shortcuts.modifiers.macCustom") }
    static var shortcutsNavTitle: String { t("shortcuts.nav.title") }
    static var shortcutsNavSubtitle: String { t("shortcuts.nav.subtitle") }
    static var shortcutsMediaTitle: String { t("shortcuts.media.title") }
    static var shortcutsMediaSubtitle: String { t("shortcuts.media.subtitle") }
    static var shortcutsRightOptionFnTitle: String { t("shortcuts.rightOptionFn.title") }
    static var shortcutsRightOptionFnSubtitle: String { t("shortcuts.rightOptionFn.subtitle") }
    static var shortcutsOpenKeyboardSettings: String { t("shortcuts.openKeyboardSettings") }
    static var shortcutsFnDriverTitle: String { t("shortcuts.fnDriver.title") }
    static func shortcutsFnDriverBadgeActive(_ a0: CVarArg) -> String { t("shortcuts.fnDriver.badgeActive", a0) }
    static var shortcutsFnDriverBadgeInstalled: String { t("shortcuts.fnDriver.badgeInstalled") }
    static var shortcutsFnDriverBadgeUserMode: String { t("shortcuts.fnDriver.badgeUserMode") }
    static func shortcutsFnDriverActive(_ a0: CVarArg) -> String { t("shortcuts.fnDriver.active", a0) }
    static var shortcutsFnDriverInstalled: String { t("shortcuts.fnDriver.installed") }
    static var shortcutsFnDriverUserMode: String { t("shortcuts.fnDriver.userMode") }
    static var shortcutsFnDriverArm64Notice: String { t("shortcuts.fnDriver.arm64Notice") }
    static var shortcutsFnDriverInstalling: String { t("shortcuts.fnDriver.installing") }
    static func shortcutsFnDriverSuccess(_ a0: CVarArg) -> String { t("shortcuts.fnDriver.success", a0) }
    static func shortcutsFnDriverSuccessReboot(_ a0: CVarArg) -> String { t("shortcuts.fnDriver.successReboot", a0) }
    static var shortcutsFnDriverNotFound: String { t("shortcuts.fnDriver.notFound") }
    static var shortcutsFnDriverInvalidSignature: String { t("shortcuts.fnDriver.invalidSignature") }
    static var shortcutsFnDriverUnsupportedArch: String { t("shortcuts.fnDriver.unsupportedArch") }
    static var shortcutsFnDriverInstallError: String { t("shortcuts.fnDriver.installError") }
    static var shortcutsFnDriverUninstall: String { t("shortcuts.fnDriver.uninstall") }
    static var shortcutsFnDriverUninstallConfirmTitle: String { t("shortcuts.fnDriver.uninstallConfirmTitle") }
    static var shortcutsFnDriverUninstallConfirmBody: String { t("shortcuts.fnDriver.uninstallConfirmBody") }
    static var shortcutsFnDriverUninstalling: String { t("shortcuts.fnDriver.uninstalling") }
    static func shortcutsFnDriverUninstallSuccess(_ a0: CVarArg) -> String { t("shortcuts.fnDriver.uninstallSuccess", a0) }
    static func shortcutsFnDriverUninstallSuccessReboot(_ a0: CVarArg) -> String { t("shortcuts.fnDriver.uninstallSuccessReboot", a0) }
    static var shortcutsFnDriverUninstallNotFound: String { t("shortcuts.fnDriver.uninstallNotFound") }
    static var shortcutsFnDriverUninstallError: String { t("shortcuts.fnDriver.uninstallError") }
    static var guideTitle: String { t("guide.title") }
    static var guideSubtitle: String { t("guide.subtitle") }
    static var guideToWindowsTitle: String { t("guide.toWindows.title") }
    static var guideToWindows1: String { t("guide.toWindows.1") }
    static var guideToWindows2: String { t("guide.toWindows.2") }
    static var guideToWindows3: String { t("guide.toWindows.3") }
    static var guideToMacTitle: String { t("guide.toMac.title") }
    static var guideToMac1: String { t("guide.toMac.1") }
    static var guideToMac2: String { t("guide.toMac.2") }
    static var guideToMac3: String { t("guide.toMac.3") }
    static var guideSymbolsTitle: String { t("guide.symbols.title") }
    static var guideSymbols1: String { t("guide.symbols.1") }
    static var guideSymbols2: String { t("guide.symbols.2") }
    static var guideSymbols3: String { t("guide.symbols.3") }
    static var dialogCancel: String { t("dialog.cancel") }
    static var uninstallTitle: String { t("uninstall.title") }
    static var uninstallSubtitle: String { t("uninstall.subtitle") }
    static var uninstallButton: String { t("uninstall.button") }
    static var uninstallConfirmTitle: String { t("uninstall.confirm.title") }
    static var uninstallConfirmMessage: String { t("uninstall.confirm.message") }
    static var uninstallConfirmAction: String { t("uninstall.confirm.action") }
    static var uninstallConfirmCancel: String { t("uninstall.confirm.cancel") }
    static var uninstallErrorMessage: String { t("uninstall.error.message") }
    static var toggleOn: String { t("toggle.on") }
    static var toggleOff: String { t("toggle.off") }
    static var trayOpen: String { t("tray.open") }
    static var trayKeyboards: String { t("tray.keyboards") }
    static var trayNoKeyboards: String { t("tray.noKeyboards") }
    static var trayLaunchAtLogin: String { t("tray.launchAtLogin") }
    static var trayQuit: String { t("tray.quit") }
    static var onboardingSetupBadge: String { t("onboarding.setup.badge") }
    static var onboardingSetupTitle: String { t("onboarding.setup.title") }
    static var onboardingSetupSubtitle: String { t("onboarding.setup.subtitle") }
    static var onboardingNextButton: String { t("onboarding.nextButton") }
    static var onboardingBackButton: String { t("onboarding.backButton") }
    static var onboardingBadge: String { t("onboarding.badge") }
    static var onboardingTitle: String { t("onboarding.title") }
    static var onboardingSubtitle: String { t("onboarding.subtitle") }
    static var onboardingStep1Title: String { t("onboarding.step1.title") }
    static var onboardingStep1Body: String { t("onboarding.step1.body") }
    static var onboardingStep2Title: String { t("onboarding.step2.title") }
    static var onboardingStep2Body: String { t("onboarding.step2.body") }
    static var onboardingStep3Title: String { t("onboarding.step3.title") }
    static var onboardingStep3Body: String { t("onboarding.step3.body") }
    static var onboardingReopenHint: String { t("onboarding.reopenHint") }
    static var onboardingStartButton: String { t("onboarding.startButton") }
    static var onboardingReopenButton: String { t("onboarding.reopenButton") }
}

enum AppInfo {
    static let version = "1.1.0"
}
