namespace BlogTestSmn.Models;

public class Comment
{
    // Usando ID como tipo int pois se trata de um projeto de teste, em um cenário real tenho usado tipo GUID para evitar colisões de ID
    public int Id { get; set; }

    // Usado required para evitar comentário sem conteúdo
    public required string Content { get; set; }

    // Usado required para garantir que o comentário esteja associado a um post
    public required int BlogPostId { get; set; }
}