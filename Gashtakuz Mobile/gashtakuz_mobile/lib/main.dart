import 'package:flutter/material.dart';

import 'src/api/gashtak_api.dart';
import 'src/screens/home_screen.dart';
import 'src/theme/app_theme.dart';

void main() {
  runApp(const GashtakUzApp());
}

class GashtakUzApp extends StatelessWidget {
  const GashtakUzApp({super.key});

  @override
  Widget build(BuildContext context) {
    final api = GashtakApi();

    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: 'GashtakUz',
      theme: buildAppTheme(),
      home: HomeScreen(api: api),
    );
  }
}
