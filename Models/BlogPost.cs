namespace BlogTestSmn.Models;

public class BlogPost
{
    // Usando ID como tipo int pois se trata de um projeto de teste, em um cenário real tenho usado tipo GUID para evitar colisões de ID
    public int Id { get; set; }

    // Usado required para evitar post sem título
    public required string Title { get; set; }

    // Usado required para evitar post sem conteúdo
    public required string Content { get; set; }

    // Relacionamento entre Post e Comments, um post pode ter vários comentários (1:N)
    public List<Comment> Comments { get; set; } = new();
}