using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace agenda2.Models
{
[Table("Produto")]
public class Produto

{

[PrimaryKey, AutoIncrement]

public int Id { get; set; }

[MaxLength(150), NotNull]

public string Descricao { get; set; } = string.Empty;


public int Quantidade { get; set; }

public decimal Preco { get; set; }

[Ignore]

public string PrecoFormatado => $"R$ {Preco:F2}";
}
}
