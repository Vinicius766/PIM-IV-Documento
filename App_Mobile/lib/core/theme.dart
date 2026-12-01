import 'package:flutter/material.dart';

// Cores baseadas na identidade visual ja usada no site (Web/index.html):
// laranja principal #ff5a2c e verde de acao (WhatsApp/confirmar) #25d366.
class AppColors {
  static const Color laranja = Color(0xFFFF5A2C);
  static const Color verde = Color(0xFF25D366);
  static const Color fundo = Color(0xFFF6F7F3);
  static const Color texto = Color(0xFF2F302D);
  static const Color erro = Color(0xFFB3261E);
}

class AppTheme {
  static ThemeData get tema {
    return ThemeData(
      useMaterial3: true,
      scaffoldBackgroundColor: AppColors.fundo,
      colorScheme: ColorScheme.fromSeed(
        seedColor: AppColors.laranja,
        primary: AppColors.laranja,
        secondary: AppColors.verde,
      ),
      appBarTheme: const AppBarTheme(
        backgroundColor: Colors.white,
        foregroundColor: AppColors.texto,
        elevation: 1,
        centerTitle: false,
      ),
      elevatedButtonTheme: ElevatedButtonThemeData(
        style: ElevatedButton.styleFrom(
          backgroundColor: AppColors.laranja,
          foregroundColor: Colors.white,
          padding: const EdgeInsets.symmetric(vertical: 14),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(10)),
          textStyle: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
        ),
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        fillColor: Colors.white,
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(10),
          borderSide: const BorderSide(color: Color(0xFFDDDDDD)),
        ),
        contentPadding: const EdgeInsets.symmetric(horizontal: 14, vertical: 12),
      ),
      cardTheme: CardThemeData(
        elevation: 2,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      ),
      fontFamily: 'Roboto',
    );
  }
}
