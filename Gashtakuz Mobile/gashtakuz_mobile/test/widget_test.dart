import 'package:flutter_test/flutter_test.dart';

import 'package:gashtakuz_mobile/main.dart';

void main() {
  testWidgets('GashtakUz auth opens', (WidgetTester tester) async {
    await tester.pumpWidget(const GashtakUzApp());

    expect(find.text('GashtakUz'), findsOneWidget);
    expect(find.text('Kirish'), findsOneWidget);
    expect(find.text('Royxatdan otish'), findsOneWidget);
  });
}
