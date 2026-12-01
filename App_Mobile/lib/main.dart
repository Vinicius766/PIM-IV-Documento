import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'core/constants.dart';
import 'core/theme.dart';
import 'providers/auth_provider.dart';
import 'providers/carrinho_provider.dart';
import 'providers/pedidos_provider.dart';
import 'providers/produtos_provider.dart';
import 'screens/splash_screen.dart';

void main() {
  runApp(const NutrioApp());
}

class NutrioApp extends StatelessWidget {
  const NutrioApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_) => AuthProvider()),
        ChangeNotifierProvider(create: (_) => ProdutosProvider()),
        ChangeNotifierProvider(create: (_) => CarrinhoProvider()),
        ChangeNotifierProvider(create: (_) => PedidosProvider()),
      ],
      child: MaterialApp(
        title: AppConfig.nomeApp,
        debugShowCheckedModeBanner: false,
        theme: AppTheme.tema,
        locale: const Locale('pt', 'BR'),
        home: const SplashScreen(),
      ),
    );
  }
}
