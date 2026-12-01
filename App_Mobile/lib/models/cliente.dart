class Cliente {
  final String cpf;
  final String nome;
  final String email;
  final String telefone;
  final String dataNascimento; // formato yyyy-MM-dd, como a API envia
  final String objetivoNutricional;

  Cliente({
    required this.cpf,
    required this.nome,
    required this.email,
    required this.telefone,
    required this.dataNascimento,
    required this.objetivoNutricional,
  });

  factory Cliente.fromJson(Map<String, dynamic> json) {
    return Cliente(
      cpf: json['cpf']?.toString() ?? '',
      nome: json['nome']?.toString() ?? '',
      email: json['email']?.toString() ?? '',
      telefone: json['telefone']?.toString() ?? '',
      dataNascimento: json['dataNascimento']?.toString() ?? '',
      objetivoNutricional: json['objetivoNutricional']?.toString() ?? '',
    );
  }
}
