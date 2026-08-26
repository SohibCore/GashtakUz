typedef JsonMap = Map<String, dynamic>;

String _s(JsonMap json, String key) => json[key]?.toString() ?? '';
int _i(JsonMap json, String key) => json[key] is int ? json[key] as int : int.tryParse('${json[key]}') ?? 0;
double _d(JsonMap json, String key) => json[key] is num ? (json[key] as num).toDouble() : double.tryParse('${json[key]}') ?? 0;

class UserDto {
  const UserDto({
    required this.id,
    required this.userName,
    required this.password,
    required this.fullName,
    required this.shortName,
    required this.phoneNumber,
    required this.email,
    this.profileImage,
  });

  final int id;
  final String userName;
  final String password;
  final String fullName;
  final String shortName;
  final String phoneNumber;
  final String email;
  final String? profileImage;

  factory UserDto.fromJson(JsonMap json) => UserDto(
        id: _i(json, 'id'),
        userName: _s(json, 'userName'),
        password: _s(json, 'password'),
        fullName: _s(json, 'fullName'),
        shortName: _s(json, 'shortName'),
        phoneNumber: _s(json, 'phoneNumber'),
        email: _s(json, 'email'),
        profileImage: json['profileImage']?.toString(),
      );
}

class CreateUserDto {
  const CreateUserDto({
    required this.userName,
    required this.password,
    required this.fullName,
    required this.shortName,
    required this.phoneNumber,
    required this.email,
    this.profileImage,
  });

  final String userName;
  final String password;
  final String fullName;
  final String shortName;
  final String phoneNumber;
  final String email;
  final String? profileImage;

  JsonMap toJson() => {
        'userName': userName,
        'password': password,
        'fullName': fullName,
        'shortName': shortName,
        'phoneNumber': phoneNumber,
        'email': email,
        'profileImage': profileImage,
      };
}

class UpdateUserDto extends CreateUserDto {
  const UpdateUserDto({
    required this.id,
    required super.userName,
    required super.password,
    required super.fullName,
    required super.shortName,
    required super.phoneNumber,
    required super.email,
    super.profileImage,
  });

  final int id;

  @override
  JsonMap toJson() => {'id': id, ...super.toJson()};
}

class RoleDto {
  const RoleDto({required this.id, required this.name, this.description});

  final int id;
  final String name;
  final String? description;

  factory RoleDto.fromJson(JsonMap json) => RoleDto(
        id: _i(json, 'id'),
        name: _s(json, 'name'),
        description: json['description']?.toString(),
      );
}

class CreateRoleDto {
  const CreateRoleDto({required this.name, this.description});

  final String name;
  final String? description;

  JsonMap toJson() => {'name': name, 'description': description};
}

class UpdateRoleDto extends CreateRoleDto {
  const UpdateRoleDto({required this.id, required super.name, super.description});

  final int id;

  @override
  JsonMap toJson() => {'id': id, ...super.toJson()};
}

class PenaltyRuleDto {
  const PenaltyRuleDto({
    required this.id,
    required this.groupId,
    required this.absenceFine,
    required this.lateFine,
    required this.gracePeriodMinutes,
  });

  final int id;
  final int groupId;
  final double absenceFine;
  final double lateFine;
  final int gracePeriodMinutes;

  factory PenaltyRuleDto.fromJson(JsonMap json) => PenaltyRuleDto(
        id: _i(json, 'id'),
        groupId: _i(json, 'groupId'),
        absenceFine: _d(json, 'absenceFine'),
        lateFine: _d(json, 'lateFine'),
        gracePeriodMinutes: _i(json, 'gracePeriodMinutes'),
      );
}

class CreatePenaltyRuleDto {
  const CreatePenaltyRuleDto({
    required this.groupId,
    required this.absenceFine,
    required this.lateFine,
    required this.gracePeriodMinutes,
  });

  final int groupId;
  final double absenceFine;
  final double lateFine;
  final int gracePeriodMinutes;

  JsonMap toJson() => {
        'groupId': groupId,
        'absenceFine': absenceFine,
        'lateFine': lateFine,
        'gracePeriodMinutes': gracePeriodMinutes,
      };
}

class UpdatePenaltyRuleDto extends CreatePenaltyRuleDto {
  const UpdatePenaltyRuleDto({
    required this.id,
    required super.groupId,
    required super.absenceFine,
    required super.lateFine,
    required super.gracePeriodMinutes,
  });

  final int id;

  @override
  JsonMap toJson() => {
        'id': id,
        'absenceFine': absenceFine,
        'lateFine': lateFine,
        'gracePeriodMinutes': gracePeriodMinutes,
      };
}
