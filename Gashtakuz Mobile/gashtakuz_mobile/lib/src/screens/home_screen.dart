import 'package:flutter/material.dart';

import '../api/gashtak_api.dart';
import '../models/gashtak_models.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key, required this.api});

  final GashtakApi api;

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  int _index = 0;
  int _reloadToken = 0;

  void _reload() => setState(() => _reloadToken++);

  @override
  Widget build(BuildContext context) {
    final pages = [
      _UsersPage(api: widget.api, reloadToken: _reloadToken),
      _RolesPage(api: widget.api, reloadToken: _reloadToken),
      _PenaltyRulesPage(api: widget.api, reloadToken: _reloadToken),
    ];

    return Scaffold(
      appBar: AppBar(
        title: const Text('GashtakUz'),
        actions: [
          IconButton(
            tooltip: 'Yangilash',
            onPressed: _reload,
            icon: const Icon(Icons.refresh_rounded),
          ),
        ],
      ),
      body: SafeArea(child: pages[_index]),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _index,
        onDestinationSelected: (value) => setState(() => _index = value),
        destinations: const [
          NavigationDestination(
            icon: Icon(Icons.people_outline_rounded),
            selectedIcon: Icon(Icons.people_rounded),
            label: 'Users',
          ),
          NavigationDestination(
            icon: Icon(Icons.badge_outlined),
            selectedIcon: Icon(Icons.badge_rounded),
            label: 'Roles',
          ),
          NavigationDestination(
            icon: Icon(Icons.rule_outlined),
            selectedIcon: Icon(Icons.rule_rounded),
            label: 'Rules',
          ),
        ],
      ),
    );
  }
}

class _UsersPage extends StatefulWidget {
  const _UsersPage({required this.api, required this.reloadToken});

  final GashtakApi api;
  final int reloadToken;

  @override
  State<_UsersPage> createState() => _UsersPageState();
}

class _UsersPageState extends State<_UsersPage> {
  final _search = TextEditingController();
  late Future<List<UserDto>> _future;

  @override
  void initState() {
    super.initState();
    _future = _load();
  }

  @override
  void didUpdateWidget(covariant _UsersPage oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.reloadToken != widget.reloadToken) _refresh();
  }

  Future<List<UserDto>> _load() => widget.api.getUsers(fullName: _search.text);

  void _refresh() => setState(() => _future = _load());

  @override
  void dispose() {
    _search.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _EntityScaffold(
      title: 'Foydalanuvchilar',
      subtitle: 'UserController bilan ishlaydi',
      search: _search,
      onSearch: _refresh,
      onCreate: () async {
        final result = await showDialog<CreateUserDto>(
          context: context,
          builder: (_) => const _UserDialog(),
        );
        if (!mounted) return;
        if (result != null) {
          await _guard(context, () => widget.api.createUser(result));
          _refresh();
        }
      },
      child: FutureBuilder<List<UserDto>>(
        future: _future,
        builder: (context, snapshot) => _AsyncBody(
          snapshot: snapshot,
          emptyText: 'Foydalanuvchi topilmadi',
          itemBuilder: (context, users) => ListView.separated(
            itemCount: users.length,
            separatorBuilder: (_, __) => const SizedBox(height: 10),
            itemBuilder: (context, index) {
              final user = users[index];
              return _InfoTile(
                title: user.fullName,
                leadingText: user.shortName.isEmpty ? user.userName : user.shortName,
                lines: [
                  user.userName,
                  user.phoneNumber,
                  user.email,
                ],
                onEdit: () async {
                  final result = await showDialog<UpdateUserDto>(
                    context: context,
                    builder: (_) => _UserDialog(user: user),
                  );
                  if (!mounted) return;
                  if (result != null) {
                    await _guard(context, () => widget.api.updateUser(result));
                    _refresh();
                  }
                },
                onDelete: () async {
                  final confirmed = await _confirmDelete(context);
                  if (!mounted) return;
                  if (confirmed) {
                    await _guard(context, () => widget.api.deleteUser(user.id));
                    _refresh();
                  }
                },
              );
            },
          ),
        ),
      ),
    );
  }
}

class _RolesPage extends StatefulWidget {
  const _RolesPage({required this.api, required this.reloadToken});

  final GashtakApi api;
  final int reloadToken;

  @override
  State<_RolesPage> createState() => _RolesPageState();
}

class _RolesPageState extends State<_RolesPage> {
  final _search = TextEditingController();
  late Future<List<RoleDto>> _future;

  @override
  void initState() {
    super.initState();
    _future = _load();
  }

  @override
  void didUpdateWidget(covariant _RolesPage oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.reloadToken != widget.reloadToken) _refresh();
  }

  Future<List<RoleDto>> _load() => widget.api.getRoles(name: _search.text);

  void _refresh() => setState(() => _future = _load());

  @override
  void dispose() {
    _search.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _EntityScaffold(
      title: 'Rollar',
      subtitle: 'RoleController bilan ishlaydi',
      search: _search,
      onSearch: _refresh,
      onCreate: () async {
        final result = await showDialog<CreateRoleDto>(
          context: context,
          builder: (_) => const _RoleDialog(),
        );
        if (!mounted) return;
        if (result != null) {
          await _guard(context, () => widget.api.createRole(result));
          _refresh();
        }
      },
      child: FutureBuilder<List<RoleDto>>(
        future: _future,
        builder: (context, snapshot) => _AsyncBody(
          snapshot: snapshot,
          emptyText: 'Rol topilmadi',
          itemBuilder: (context, roles) => ListView.separated(
            itemCount: roles.length,
            separatorBuilder: (_, __) => const SizedBox(height: 10),
            itemBuilder: (context, index) {
              final role = roles[index];
              return _InfoTile(
                title: role.name,
                leadingText: '#${role.id}',
                lines: [role.description ?? 'Izoh yoq'],
                onEdit: () async {
                  final result = await showDialog<UpdateRoleDto>(
                    context: context,
                    builder: (_) => _RoleDialog(role: role),
                  );
                  if (!mounted) return;
                  if (result != null) {
                    await _guard(context, () => widget.api.updateRole(result));
                    _refresh();
                  }
                },
                onDelete: () async {
                  final confirmed = await _confirmDelete(context);
                  if (!mounted) return;
                  if (confirmed) {
                    await _guard(context, () => widget.api.deleteRole(role.id));
                    _refresh();
                  }
                },
              );
            },
          ),
        ),
      ),
    );
  }
}

class _PenaltyRulesPage extends StatefulWidget {
  const _PenaltyRulesPage({required this.api, required this.reloadToken});

  final GashtakApi api;
  final int reloadToken;

  @override
  State<_PenaltyRulesPage> createState() => _PenaltyRulesPageState();
}

class _PenaltyRulesPageState extends State<_PenaltyRulesPage> {
  final _search = TextEditingController();
  late Future<List<PenaltyRuleDto>> _future;

  @override
  void initState() {
    super.initState();
    _future = _load();
  }

  @override
  void didUpdateWidget(covariant _PenaltyRulesPage oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.reloadToken != widget.reloadToken) _refresh();
  }

  Future<List<PenaltyRuleDto>> _load() {
    return widget.api.getPenaltyRules(groupId: int.tryParse(_search.text));
  }

  void _refresh() => setState(() => _future = _load());

  @override
  void dispose() {
    _search.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _EntityScaffold(
      title: 'Jarima qoidalari',
      subtitle: 'PenaltyRuleController bilan ishlaydi',
      search: _search,
      searchHint: 'GroupId boyicha qidirish',
      onSearch: _refresh,
      onCreate: () async {
        final result = await showDialog<CreatePenaltyRuleDto>(
          context: context,
          builder: (_) => const _PenaltyRuleDialog(),
        );
        if (!mounted) return;
        if (result != null) {
          await _guard(context, () => widget.api.createPenaltyRule(result));
          _refresh();
        }
      },
      child: FutureBuilder<List<PenaltyRuleDto>>(
        future: _future,
        builder: (context, snapshot) => _AsyncBody(
          snapshot: snapshot,
          emptyText: 'Qoida topilmadi',
          itemBuilder: (context, rules) => ListView.separated(
            itemCount: rules.length,
            separatorBuilder: (_, __) => const SizedBox(height: 10),
            itemBuilder: (context, index) {
              final rule = rules[index];
              return _InfoTile(
                title: 'Group #${rule.groupId}',
                leadingText: '${rule.gracePeriodMinutes}m',
                lines: [
                  'Kelmadi: ${rule.absenceFine.toStringAsFixed(0)}',
                  'Kechikdi: ${rule.lateFine.toStringAsFixed(0)}',
                ],
                onEdit: () async {
                  final result = await showDialog<UpdatePenaltyRuleDto>(
                    context: context,
                    builder: (_) => _PenaltyRuleDialog(rule: rule),
                  );
                  if (!mounted) return;
                  if (result != null) {
                    await _guard(context, () => widget.api.updatePenaltyRule(result));
                    _refresh();
                  }
                },
                onDelete: () async {
                  final confirmed = await _confirmDelete(context);
                  if (!mounted) return;
                  if (confirmed) {
                    await _guard(context, () => widget.api.deletePenaltyRule(rule.id));
                    _refresh();
                  }
                },
              );
            },
          ),
        ),
      ),
    );
  }
}

class _EntityScaffold extends StatelessWidget {
  const _EntityScaffold({
    required this.title,
    required this.subtitle,
    required this.search,
    required this.onSearch,
    required this.onCreate,
    required this.child,
    this.searchHint = 'Qidirish',
  });

  final String title;
  final String subtitle;
  final TextEditingController search;
  final VoidCallback onSearch;
  final VoidCallback onCreate;
  final Widget child;
  final String searchHint;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.fromLTRB(16, 8, 16, 16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(title, style: Theme.of(context).textTheme.headlineSmall),
                    Text(subtitle, style: Theme.of(context).textTheme.bodySmall),
                  ],
                ),
              ),
              FilledButton.icon(
                onPressed: onCreate,
                icon: const Icon(Icons.add_rounded),
                label: const Text('Yangi'),
              ),
            ],
          ),
          const SizedBox(height: 14),
          TextField(
            controller: search,
            textInputAction: TextInputAction.search,
            onSubmitted: (_) => onSearch(),
            decoration: InputDecoration(
              hintText: searchHint,
              prefixIcon: const Icon(Icons.search_rounded),
              suffixIcon: IconButton(
                tooltip: 'Qidirish',
                onPressed: onSearch,
                icon: const Icon(Icons.arrow_forward_rounded),
              ),
            ),
          ),
          const SizedBox(height: 14),
          Expanded(child: child),
        ],
      ),
    );
  }
}

class _AsyncBody<T> extends StatelessWidget {
  const _AsyncBody({
    required this.snapshot,
    required this.itemBuilder,
    required this.emptyText,
  });

  final AsyncSnapshot<List<T>> snapshot;
  final Widget Function(BuildContext context, List<T> data) itemBuilder;
  final String emptyText;

  @override
  Widget build(BuildContext context) {
    if (snapshot.connectionState == ConnectionState.waiting) {
      return const Center(child: CircularProgressIndicator());
    }
    if (snapshot.hasError) {
      return _StatePanel(
        icon: Icons.cloud_off_rounded,
        title: 'Backend bilan aloqa yoq',
        message: snapshot.error.toString(),
      );
    }
    final data = snapshot.data ?? [];
    if (data.isEmpty) {
      return _StatePanel(
        icon: Icons.inbox_outlined,
        title: emptyText,
        message: 'Backend 404 yoki bosh royxat qaytardi.',
      );
    }
    return itemBuilder(context, data);
  }
}

class _InfoTile extends StatelessWidget {
  const _InfoTile({
    required this.title,
    required this.leadingText,
    required this.lines,
    required this.onEdit,
    required this.onDelete,
  });

  final String title;
  final String leadingText;
  final List<String> lines;
  final VoidCallback onEdit;
  final VoidCallback onDelete;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Row(
          children: [
            CircleAvatar(
              radius: 24,
              child: Text(
                leadingText.length > 3 ? leadingText.substring(0, 3) : leadingText,
                maxLines: 1,
                overflow: TextOverflow.clip,
              ),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    title,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  const SizedBox(height: 3),
                  for (final line in lines.where((line) => line.trim().isNotEmpty))
                    Text(
                      line,
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                      style: Theme.of(context).textTheme.bodySmall,
                    ),
                ],
              ),
            ),
            IconButton(
              tooltip: 'Tahrirlash',
              onPressed: onEdit,
              icon: const Icon(Icons.edit_outlined),
            ),
            IconButton(
              tooltip: 'Ochirish',
              onPressed: onDelete,
              icon: const Icon(Icons.delete_outline_rounded),
            ),
          ],
        ),
      ),
    );
  }
}

class _StatePanel extends StatelessWidget {
  const _StatePanel({required this.icon, required this.title, required this.message});

  final IconData icon;
  final String title;
  final String message;

  @override
  Widget build(BuildContext context) {
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(icon, size: 42, color: Theme.of(context).colorScheme.primary),
            const SizedBox(height: 12),
            Text(title, textAlign: TextAlign.center, style: Theme.of(context).textTheme.titleMedium),
            const SizedBox(height: 6),
            Text(message, textAlign: TextAlign.center, style: Theme.of(context).textTheme.bodySmall),
          ],
        ),
      ),
    );
  }
}

class _UserDialog extends StatefulWidget {
  const _UserDialog({this.user});

  final UserDto? user;

  @override
  State<_UserDialog> createState() => _UserDialogState();
}

class _UserDialogState extends State<_UserDialog> {
  final _form = GlobalKey<FormState>();
  late final _userName = TextEditingController(text: widget.user?.userName);
  late final _password = TextEditingController(text: widget.user?.password);
  late final _fullName = TextEditingController(text: widget.user?.fullName);
  late final _shortName = TextEditingController(text: widget.user?.shortName);
  late final _phone = TextEditingController(text: widget.user?.phoneNumber);
  late final _email = TextEditingController(text: widget.user?.email);
  late final _image = TextEditingController(text: widget.user?.profileImage);

  @override
  void dispose() {
    _userName.dispose();
    _password.dispose();
    _fullName.dispose();
    _shortName.dispose();
    _phone.dispose();
    _email.dispose();
    _image.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _FormDialog(
      title: widget.user == null ? 'User yaratish' : 'User tahrirlash',
      formKey: _form,
      fields: [
        _field(_userName, 'UserName'),
        _field(_password, 'Password'),
        _field(_fullName, 'FullName'),
        _field(_shortName, 'ShortName'),
        _field(_phone, 'PhoneNumber'),
        _field(_email, 'Email'),
        _field(_image, 'ProfileImage', required: false),
      ],
      onSubmit: () {
        if (!_form.currentState!.validate()) return;
        if (widget.user == null) {
          Navigator.of(context).pop(
            CreateUserDto(
              userName: _userName.text,
              password: _password.text,
              fullName: _fullName.text,
              shortName: _shortName.text,
              phoneNumber: _phone.text,
              email: _email.text,
              profileImage: _nullable(_image.text),
            ),
          );
          return;
        }
        Navigator.of(context).pop(
          UpdateUserDto(
            id: widget.user!.id,
            userName: _userName.text,
            password: _password.text,
            fullName: _fullName.text,
            shortName: _shortName.text,
            phoneNumber: _phone.text,
            email: _email.text,
            profileImage: _nullable(_image.text),
          ),
        );
      },
    );
  }
}

class _RoleDialog extends StatefulWidget {
  const _RoleDialog({this.role});

  final RoleDto? role;

  @override
  State<_RoleDialog> createState() => _RoleDialogState();
}

class _RoleDialogState extends State<_RoleDialog> {
  final _form = GlobalKey<FormState>();
  late final _name = TextEditingController(text: widget.role?.name);
  late final _description = TextEditingController(text: widget.role?.description);

  @override
  void dispose() {
    _name.dispose();
    _description.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _FormDialog(
      title: widget.role == null ? 'Rol yaratish' : 'Rol tahrirlash',
      formKey: _form,
      fields: [
        _field(_name, 'Name'),
        _field(_description, 'Description', required: false),
      ],
      onSubmit: () {
        if (!_form.currentState!.validate()) return;
        if (widget.role == null) {
          Navigator.of(context).pop(
            CreateRoleDto(name: _name.text, description: _nullable(_description.text)),
          );
          return;
        }
        Navigator.of(context).pop(
          UpdateRoleDto(
            id: widget.role!.id,
            name: _name.text,
            description: _nullable(_description.text),
          ),
        );
      },
    );
  }
}

class _PenaltyRuleDialog extends StatefulWidget {
  const _PenaltyRuleDialog({this.rule});

  final PenaltyRuleDto? rule;

  @override
  State<_PenaltyRuleDialog> createState() => _PenaltyRuleDialogState();
}

class _PenaltyRuleDialogState extends State<_PenaltyRuleDialog> {
  final _form = GlobalKey<FormState>();
  late final _groupId = TextEditingController(text: widget.rule?.groupId.toString());
  late final _absence = TextEditingController(text: widget.rule?.absenceFine.toString());
  late final _late = TextEditingController(text: widget.rule?.lateFine.toString());
  late final _grace = TextEditingController(text: widget.rule?.gracePeriodMinutes.toString());

  @override
  void dispose() {
    _groupId.dispose();
    _absence.dispose();
    _late.dispose();
    _grace.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _FormDialog(
      title: widget.rule == null ? 'Qoida yaratish' : 'Qoida tahrirlash',
      formKey: _form,
      fields: [
        _field(_groupId, 'GroupId', number: true, enabled: widget.rule == null),
        _field(_absence, 'AbsenceFine', number: true),
        _field(_late, 'LateFine', number: true),
        _field(_grace, 'GracePeriodMinutes', number: true),
      ],
      onSubmit: () {
        if (!_form.currentState!.validate()) return;
        if (widget.rule == null) {
          Navigator.of(context).pop(
            CreatePenaltyRuleDto(
              groupId: int.parse(_groupId.text),
              absenceFine: double.parse(_absence.text),
              lateFine: double.parse(_late.text),
              gracePeriodMinutes: int.parse(_grace.text),
            ),
          );
          return;
        }
        Navigator.of(context).pop(
          UpdatePenaltyRuleDto(
            id: widget.rule!.id,
            groupId: widget.rule!.groupId,
            absenceFine: double.parse(_absence.text),
            lateFine: double.parse(_late.text),
            gracePeriodMinutes: int.parse(_grace.text),
          ),
        );
      },
    );
  }
}

class _FormDialog extends StatelessWidget {
  const _FormDialog({
    required this.title,
    required this.formKey,
    required this.fields,
    required this.onSubmit,
  });

  final String title;
  final GlobalKey<FormState> formKey;
  final List<Widget> fields;
  final VoidCallback onSubmit;

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: Text(title),
      content: SizedBox(
        width: 420,
        child: Form(
          key: formKey,
          child: SingleChildScrollView(
            child: Column(mainAxisSize: MainAxisSize.min, children: fields),
          ),
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.of(context).pop(),
          child: const Text('Bekor'),
        ),
        FilledButton(
          onPressed: onSubmit,
          child: const Text('Saqlash'),
        ),
      ],
    );
  }
}

Widget _field(
  TextEditingController controller,
  String label, {
  bool required = true,
  bool number = false,
  bool enabled = true,
}) {
  return Padding(
    padding: const EdgeInsets.only(bottom: 12),
    child: TextFormField(
      controller: controller,
      enabled: enabled,
      keyboardType: number ? TextInputType.number : TextInputType.text,
      decoration: InputDecoration(labelText: label),
      validator: (value) {
        if (!required) return null;
        if (value == null || value.trim().isEmpty) return 'Majburiy maydon';
        if (number && double.tryParse(value) == null) return 'Raqam kiriting';
        return null;
      },
    ),
  );
}

String? _nullable(String value) {
  final trimmed = value.trim();
  return trimmed.isEmpty ? null : trimmed;
}

Future<void> _guard(BuildContext context, Future<dynamic> Function() action) async {
  try {
    await action();
    if (!context.mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(content: Text('Saqlandi')),
    );
  } catch (error) {
    if (!context.mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(content: Text(error.toString())),
    );
  }
}

Future<bool> _confirmDelete(BuildContext context) async {
  return await showDialog<bool>(
        context: context,
        builder: (context) => AlertDialog(
          title: const Text('Ochirish'),
          content: const Text('Bu yozuv ochirilsinmi?'),
          actions: [
            TextButton(
              onPressed: () => Navigator.of(context).pop(false),
              child: const Text('Bekor'),
            ),
            FilledButton(
              onPressed: () => Navigator.of(context).pop(true),
              child: const Text('Ochirish'),
            ),
          ],
        ),
      ) ??
      false;
}
