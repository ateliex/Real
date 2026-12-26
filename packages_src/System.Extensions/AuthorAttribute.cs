namespace System;

/// <summary>
/// Diz quem escreveu a classe ou o membro, seja pessoa ou IA. Quem reescreve um trecho acrescenta o seu nome;
/// ajuste pequeno fica só no Git.
/// </summary>
[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
public class AuthorAttribute : Attribute
{
    public string Name { get; }

    public AuthorAttribute(string name)
    {
        Name = name;
    }
}
