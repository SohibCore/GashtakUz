import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/gashtak_models.dart';

const String _configuredBaseUrl = String.fromEnvironment(
  'API_BASE_URL',
  defaultValue: 'http://10.0.2.2:5090/api',
);

class ApiException implements Exception {
  const ApiException(this.message, this.statusCode);

  final String message;
  final int statusCode;

  @override
  String toString() => 'ApiException($statusCode): $message';
}

class GashtakApi {
  GashtakApi({http.Client? client, String? baseUrl})
      : _client = client ?? http.Client(),
        baseUrl = (baseUrl ?? _configuredBaseUrl).replaceFirst(RegExp(r'/$'), '');

  final http.Client _client;
  final String baseUrl;

  Future<UserDto> login({
    required String phoneNumber,
    required String password,
  }) async {
    final List<UserDto> users;
    try {
      users = await getUsers();
    } catch (_) {
      throw const ApiException('Telefon raqam yoki parol notogri', 401);
    }
    final normalizedPhone = _normalizePhone(phoneNumber);

    for (final user in users) {
      if (_normalizePhone(user.phoneNumber) == normalizedPhone &&
          user.password == password) {
        return user;
      }
    }

    throw const ApiException('Telefon raqam yoki parol notogri', 401);
  }

  Future<UserDto> register({
    required String fullName,
    required String phoneNumber,
    required String password,
  }) {
    final normalizedPhone = _normalizePhone(phoneNumber);
    return createUser(
      CreateUserDto(
        userName: normalizedPhone,
        password: password,
        fullName: fullName.trim(),
        shortName: _shortName(fullName),
        phoneNumber: phoneNumber.trim(),
        email: '$normalizedPhone@gashtakuz.local',
      ),
    );
  }

  Future<List<UserDto>> getUsers({String? userName, String? fullName}) async {
    final json = await _getList(
      'User/GetList',
      {
        if (userName != null && userName.trim().isNotEmpty) 'UserName': userName,
        if (fullName != null && fullName.trim().isNotEmpty) 'FullName': fullName,
      },
    );
    return json.map(UserDto.fromJson).toList();
  }

  Future<UserDto> createUser(CreateUserDto dto) async {
    return UserDto.fromJson(await _send('POST', 'User/Create', body: dto.toJson()));
  }

  Future<UserDto> updateUser(UpdateUserDto dto) async {
    return UserDto.fromJson(await _send('PATCH', 'User/Update', body: dto.toJson()));
  }

  Future<void> deleteUser(int id) async {
    await _send('DELETE', 'User/Delete/$id', expectBody: false);
  }

  Future<List<RoleDto>> getRoles({String? name}) async {
    final json = await _getList(
      'Role/GetList',
      {if (name != null && name.trim().isNotEmpty) 'Name': name},
    );
    return json.map(RoleDto.fromJson).toList();
  }

  Future<RoleDto> createRole(CreateRoleDto dto) async {
    return RoleDto.fromJson(await _send('POST', 'Role/Create', body: dto.toJson()));
  }

  Future<RoleDto> updateRole(UpdateRoleDto dto) async {
    return RoleDto.fromJson(await _send('PATCH', 'Role/Update', body: dto.toJson()));
  }

  Future<void> deleteRole(int id) async {
    await _send('DELETE', 'Role/Delete/$id', expectBody: false);
  }

  Future<List<PenaltyRuleDto>> getPenaltyRules({int? groupId}) async {
    final json = await _getList(
      'PenaltyRule/GetList',
      {if (groupId != null) 'GroupId': groupId.toString()},
    );
    return json.map(PenaltyRuleDto.fromJson).toList();
  }

  Future<PenaltyRuleDto> createPenaltyRule(CreatePenaltyRuleDto dto) async {
    return PenaltyRuleDto.fromJson(
      await _send('POST', 'PenaltyRule/Create', body: dto.toJson()),
    );
  }

  Future<PenaltyRuleDto> updatePenaltyRule(UpdatePenaltyRuleDto dto) async {
    return PenaltyRuleDto.fromJson(
      await _send('PATCH', 'PenaltyRule/Update', body: dto.toJson()),
    );
  }

  Future<void> deletePenaltyRule(int id) async {
    await _send('DELETE', 'PenaltyRule/Delete/$id', expectBody: false);
  }

  Future<List<JsonMap>> _getList(String path, Map<String, String> query) async {
    final responseJson = await _send('GET', path, query: query);
    if (responseJson is! List) {
      throw const ApiException('Backend list qaytarmadi', 500);
    }
    return responseJson.cast<JsonMap>();
  }

  Future<dynamic> _send(
    String method,
    String path, {
    Map<String, String>? query,
    JsonMap? body,
    bool expectBody = true,
  }) async {
    final uri = Uri.parse('$baseUrl/$path').replace(queryParameters: query);
    final request = http.Request(method, uri);
    request.headers['Accept'] = 'application/json';
    if (body != null) {
      request.headers['Content-Type'] = 'application/json';
      request.body = jsonEncode(body);
    }

    final streamed = await _client.send(request);
    final response = await http.Response.fromStream(streamed);
    if (response.statusCode >= 200 && response.statusCode < 300) {
      if (!expectBody || response.body.trim().isEmpty) return null;
      return jsonDecode(response.body);
    }

    final message = response.body.trim().isEmpty
        ? 'Request bajarilmadi'
        : response.body.replaceAll('"', '');
    throw ApiException(message, response.statusCode);
  }
}

String _normalizePhone(String value) {
  return value.replaceAll(RegExp(r'[^0-9+]'), '');
}

String _shortName(String fullName) {
  final parts = fullName
      .trim()
      .split(RegExp(r'\s+'))
      .where((part) => part.isNotEmpty)
      .toList();
  if (parts.isEmpty) return 'User';
  if (parts.length == 1) return parts.first;
  return '${parts.first[0]}${parts[1][0]}'.toUpperCase();
}
