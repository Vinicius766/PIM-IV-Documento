// Configuracoes gerais do app.
//
// IMPORTANTE (rede do emulador/dispositivo):
// O backend (PIM_Nutricao) roda em http://localhost:5000 na maquina onde o
// WinForms esta aberto. "localhost" dentro de um EMULADOR Android nao aponta
// para o computador, e sim para o proprio emulador. Por isso:
//
//   - Emulador Android padrao  -> use http://10.0.2.2:5000
//   - iOS Simulator            -> pode usar http://localhost:5000
//   - Celular fisico (Wi-Fi)   -> use o IP da maquina na rede, ex.: http://192.168.0.10:5000
//
// Troque o valor abaixo conforme o ambiente usado na apresentacao.
class AppConfig {
  static const String apiBaseUrl = 'http://10.0.2.2:5016';

  static const Duration timeoutRequisicao = Duration(seconds: 10);

  static const String nomeApp = 'Nutri-O Delivery';
}
