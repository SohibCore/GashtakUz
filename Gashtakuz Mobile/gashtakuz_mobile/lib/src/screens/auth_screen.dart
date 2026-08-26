import 'package:flutter/material.dart';

import '../api/gashtak_api.dart';
import '../models/gashtak_models.dart';

class AuthScreen extends StatefulWidget {
  const AuthScreen({super.key, required this.api});

  final GashtakApi api;

  @override
  State<AuthScreen> createState() => _AuthScreenState();
}

class _AuthScreenState extends State<AuthScreen> {
  bool _register = false;
  UserDto? _currentUser;

  void _showRegister() => setState(() => _register = true);

  void _showLogin() => setState(() => _register = false);

  void _setUser(UserDto user) => setState(() => _currentUser = user);

  @override
  Widget build(BuildContext context) {
    if (_currentUser != null) {
      return _WelcomeView(user: _currentUser!);
    }

    return Scaffold(
      backgroundColor: const Color(0xFF121212),
      body: SafeArea(
        child: AnimatedSwitcher(
          duration: const Duration(milliseconds: 220),
          child: _register
              ? _RegisterView(
                  key: const ValueKey('register'),
                  api: widget.api,
                  onLoginTap: _showLogin,
                  onRegistered: _setUser,
                )
              : _LoginView(
                  key: const ValueKey('login'),
                  api: widget.api,
                  onRegisterTap: _showRegister,
                  onLoggedIn: _setUser,
                ),
        ),
      ),
    );
  }
}

class _LoginView extends StatefulWidget {
  const _LoginView({
    super.key,
    required this.api,
    required this.onRegisterTap,
    required this.onLoggedIn,
  });

  final GashtakApi api;
  final VoidCallback onRegisterTap;
  final ValueChanged<UserDto> onLoggedIn;

  @override
  State<_LoginView> createState() => _LoginViewState();
}

class _LoginViewState extends State<_LoginView> {
  final _formKey = GlobalKey<FormState>();
  final _phone = TextEditingController();
  final _password = TextEditingController();
  bool _loading = false;

  @override
  void dispose() {
    _phone.dispose();
    _password.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    if (!_formKey.currentState!.validate()) return;
    setState(() => _loading = true);
    try {
      final user = await widget.api.login(
        phoneNumber: _phone.text,
        password: _password.text,
      );
      if (!mounted) return;
      widget.onLoggedIn(user);
    } catch (error) {
      if (!mounted) return;
      _showError(context, error);
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return _AuthFrame(
      icon: Icons.groups_2_outlined,
      iconColor: const Color(0xFF62A8FF),
      iconBackground: const Color(0xFF072D5B),
      title: 'GashtakUz',
      subtitle: 'Qarindoshlar yig-ilishini boshqaring',
      child: Form(
        key: _formKey,
        child: Column(
          children: [
            _AuthInput(
              controller: _phone,
              label: 'Telefon raqam',
              hint: '+998 90 123 45 67',
              keyboardType: TextInputType.phone,
            ),
            const SizedBox(height: 16),
            _AuthInput(
              controller: _password,
              label: 'Parol',
              hint: 'Parolingizni kiriting',
              obscureText: true,
            ),
            const SizedBox(height: 24),
            _PrimaryButton(
              label: 'Kirish',
              color: const Color(0xFF347FDB),
              loading: _loading,
              onPressed: _submit,
            ),
            const SizedBox(height: 26),
            const _DividerText(text: 'yoki'),
            const SizedBox(height: 26),
            _OutlineButton(
              label: 'Royxatdan otish',
              onPressed: widget.onRegisterTap,
            ),
          ],
        ),
      ),
    );
  }
}

class _RegisterView extends StatefulWidget {
  const _RegisterView({
    super.key,
    required this.api,
    required this.onLoginTap,
    required this.onRegistered,
  });

  final GashtakApi api;
  final VoidCallback onLoginTap;
  final ValueChanged<UserDto> onRegistered;

  @override
  State<_RegisterView> createState() => _RegisterViewState();
}

class _RegisterViewState extends State<_RegisterView> {
  final _formKey = GlobalKey<FormState>();
  final _fullName = TextEditingController();
  final _phone = TextEditingController();
  final _password = TextEditingController();
  bool _loading = false;

  @override
  void dispose() {
    _fullName.dispose();
    _phone.dispose();
    _password.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    if (!_formKey.currentState!.validate()) return;
    setState(() => _loading = true);
    try {
      final user = await widget.api.register(
        fullName: _fullName.text,
        phoneNumber: _phone.text,
        password: _password.text,
      );
      if (!mounted) return;
      widget.onRegistered(user);
    } catch (error) {
      if (!mounted) return;
      _showError(context, error);
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return _AuthFrame(
      icon: Icons.person_add_alt_1_outlined,
      iconColor: const Color(0xFF19D22D),
      iconBackground: const Color(0xFF0B2D0E),
      title: 'Royxatdan otish',
      subtitle: 'Bir necha soniyada boshlang',
      alignHeaderLeft: true,
      child: Form(
        key: _formKey,
        child: Column(
          children: [
            _AuthInput(
              controller: _fullName,
              label: 'Toliq ism',
              hint: 'Aliyev Vali',
            ),
            const SizedBox(height: 16),
            _AuthInput(
              controller: _phone,
              label: 'Telefon raqam',
              hint: '+998 90 123 45 67',
              keyboardType: TextInputType.phone,
            ),
            const SizedBox(height: 16),
            _AuthInput(
              controller: _password,
              label: 'Parol',
              hint: 'Kamida 8 belgi',
              obscureText: true,
              minLength: 8,
            ),
            const SizedBox(height: 24),
            _PrimaryButton(
              label: 'Royxatdan otish',
              color: const Color(0xFF00A908),
              loading: _loading,
              onPressed: _submit,
            ),
            const SizedBox(height: 18),
            _OutlineButton(
              label: 'Kirish ekraniga qaytish',
              onPressed: widget.onLoginTap,
            ),
          ],
        ),
      ),
    );
  }
}

class _AuthFrame extends StatelessWidget {
  const _AuthFrame({
    required this.icon,
    required this.iconColor,
    required this.iconBackground,
    required this.title,
    required this.subtitle,
    required this.child,
    this.alignHeaderLeft = false,
  });

  final IconData icon;
  final Color iconColor;
  final Color iconBackground;
  final String title;
  final String subtitle;
  final Widget child;
  final bool alignHeaderLeft;

  @override
  Widget build(BuildContext context) {
    return Center(
      child: SingleChildScrollView(
        padding: const EdgeInsets.symmetric(horizontal: 28, vertical: 32),
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 416),
          child: Column(
            crossAxisAlignment:
                alignHeaderLeft ? CrossAxisAlignment.start : CrossAxisAlignment.center,
            children: [
              Align(
                alignment: alignHeaderLeft ? Alignment.center : Alignment.center,
                child: Container(
                  width: 70,
                  height: 70,
                  decoration: BoxDecoration(
                    color: iconBackground,
                    borderRadius: BorderRadius.circular(18),
                  ),
                  child: Icon(icon, size: 34, color: iconColor),
                ),
              ),
              const SizedBox(height: 18),
              Text(
                title,
                textAlign: alignHeaderLeft ? TextAlign.left : TextAlign.center,
                style: const TextStyle(
                  color: Colors.white,
                  fontSize: 24,
                  fontWeight: FontWeight.w800,
                ),
              ),
              const SizedBox(height: 4),
              Text(
                subtitle,
                textAlign: alignHeaderLeft ? TextAlign.left : TextAlign.center,
                style: const TextStyle(
                  color: Color(0xFFECE0BE),
                  fontSize: 16,
                  fontWeight: FontWeight.w600,
                ),
              ),
              const SizedBox(height: 38),
              child,
            ],
          ),
        ),
      ),
    );
  }
}

class _AuthInput extends StatelessWidget {
  const _AuthInput({
    required this.controller,
    required this.label,
    required this.hint,
    this.keyboardType,
    this.obscureText = false,
    this.minLength,
  });

  final TextEditingController controller;
  final String label;
  final String hint;
  final TextInputType? keyboardType;
  final bool obscureText;
  final int? minLength;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(
          label,
          style: const TextStyle(
            color: Color(0xFFEDE7D4),
            fontSize: 16,
            fontWeight: FontWeight.w700,
          ),
        ),
        const SizedBox(height: 8),
        TextFormField(
          controller: controller,
          keyboardType: keyboardType,
          obscureText: obscureText,
          style: const TextStyle(color: Colors.white, fontSize: 18),
          cursorColor: Colors.white,
          decoration: InputDecoration(
            hintText: hint,
            hintStyle: const TextStyle(color: Color(0xFF8E8E8E)),
            filled: true,
            fillColor: const Color(0xFF181818),
            contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 15),
            border: OutlineInputBorder(
              borderRadius: BorderRadius.circular(7),
              borderSide: const BorderSide(color: Color(0xFF343434)),
            ),
            enabledBorder: OutlineInputBorder(
              borderRadius: BorderRadius.circular(7),
              borderSide: const BorderSide(color: Color(0xFF343434)),
            ),
            focusedBorder: OutlineInputBorder(
              borderRadius: BorderRadius.circular(7),
              borderSide: const BorderSide(color: Color(0xFF347FDB)),
            ),
            errorBorder: OutlineInputBorder(
              borderRadius: BorderRadius.circular(7),
              borderSide: const BorderSide(color: Color(0xFFFF5B5B)),
            ),
          ),
          validator: (value) {
            final text = value?.trim() ?? '';
            if (text.isEmpty) return 'Majburiy maydon';
            if (minLength != null && text.length < minLength!) {
              return 'Kamida $minLength belgi kiriting';
            }
            return null;
          },
        ),
      ],
    );
  }
}

class _PrimaryButton extends StatelessWidget {
  const _PrimaryButton({
    required this.label,
    required this.color,
    required this.loading,
    required this.onPressed,
  });

  final String label;
  final Color color;
  final bool loading;
  final VoidCallback onPressed;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: double.infinity,
      height: 50,
      child: FilledButton(
        onPressed: loading ? null : onPressed,
        style: FilledButton.styleFrom(
          backgroundColor: color,
          disabledBackgroundColor: color.withValues(alpha: 0.55),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
        ),
        child: loading
            ? const SizedBox(
                width: 22,
                height: 22,
                child: CircularProgressIndicator(strokeWidth: 2.5, color: Colors.white),
              )
            : Text(
                label,
                style: const TextStyle(fontSize: 17, fontWeight: FontWeight.w800),
              ),
      ),
    );
  }
}

class _OutlineButton extends StatelessWidget {
  const _OutlineButton({required this.label, required this.onPressed});

  final String label;
  final VoidCallback onPressed;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: double.infinity,
      height: 44,
      child: OutlinedButton(
        onPressed: onPressed,
        style: OutlinedButton.styleFrom(
          foregroundColor: Colors.white,
          side: const BorderSide(color: Color(0xFF494949)),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
        ),
        child: Text(
          label,
          style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w800),
        ),
      ),
    );
  }
}

class _DividerText extends StatelessWidget {
  const _DividerText({required this.text});

  final String text;

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        const Expanded(child: Divider(color: Color(0xFF282828))),
        Padding(
          padding: const EdgeInsets.symmetric(horizontal: 14),
          child: Text(text, style: const TextStyle(color: Color(0xFFD1C7AC))),
        ),
        const Expanded(child: Divider(color: Color(0xFF282828))),
      ],
    );
  }
}

class _WelcomeView extends StatelessWidget {
  const _WelcomeView({required this.user});

  final UserDto user;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFF121212),
      body: SafeArea(
        child: Center(
          child: Padding(
            padding: const EdgeInsets.all(28),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                const Icon(Icons.check_circle_outline, color: Color(0xFF19D22D), size: 64),
                const SizedBox(height: 18),
                Text(
                  'Xush kelibsiz, ${user.fullName}',
                  textAlign: TextAlign.center,
                  style: const TextStyle(
                    color: Colors.white,
                    fontSize: 24,
                    fontWeight: FontWeight.w800,
                  ),
                ),
                const SizedBox(height: 8),
                Text(
                  user.phoneNumber,
                  style: const TextStyle(color: Color(0xFFECE0BE), fontSize: 16),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

void _showError(BuildContext context, Object error) {
  ScaffoldMessenger.of(context).showSnackBar(
    SnackBar(
      backgroundColor: const Color(0xFFB3261E),
      content: Text(error.toString().replaceFirst('Exception: ', '')),
    ),
  );
}
