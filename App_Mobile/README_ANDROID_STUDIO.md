# Nutri-O Delivery - App Mobile (Flutter)

## Pre-requisitos
- Flutter SDK 3.x estavel (`flutter --version`, `flutter doctor`)
- Android Studio com plugins **Flutter** e **Dart**
- Um emulador (AVD) ou celular com depuracao USB

## Como abrir e rodar
1. Android Studio > **File > Open** > selecione esta pasta (`nutrio_delivery_app`).
2. Clique em **Pub get** quando solicitado (ou `flutter pub get` no terminal).
3. Se o Android Studio nao criar `android/local.properties`, crie com:
   ```
   sdk.dir=C:\\Users\\SEU_USUARIO\\AppData\\Local\\Android\\Sdk
   flutter.sdk=C:\\caminho\\do\\flutter
   ```
4. Escolha o emulador na barra superior e clique em **Run** (main.dart).

## Backend / URL da API
Edite `lib/core/constants.dart`:
- Emulador Android: `http://10.0.2.2:5016` (ja configurado)
- Celular fisico: `http://IP_DO_PC:5016` (mesmo Wi-Fi; libere a porta no firewall)
A API (.NET) precisa estar rodando no PC.
