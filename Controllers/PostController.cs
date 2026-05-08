using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogTestSmn.Data;
using BlogTestSmn.Models;

namespace BlogTestSmn.Controllers;

[ApiController]

// Define a rota base da API
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    // Injeção de dependência do AppDbContext para acessar o banco de dados
    private readonly AppDbContext context;

    public PostsController(AppDbContext context)
    {
        this.context = context;
    }

    //-----------------------------------------------------------------
    // Endpoint para listar todos os posts e o número de comentários associados a cada post
    // GET /api/posts
    [HttpGet]
    public IActionResult GetAllPosts()
    {
        // Busca todos os posts, incluindo comentários e converte para uma lista
        var allPosts = context.Posts
            .Include(p => p.Comments)
            .ToList();

        // Lista que será retornada
        var result = new List<object>();

        // Percorre todos os posts e cria uma lista contendo o ID, título e quantidade de comentários de cada post
        foreach (var post in allPosts)
        {
            result.Add(new
            {
                post.Id,
                post.Title,

                // Quantidade de comentários do post
                CommentsCount = post.Comments.Count
            });
        }

        return Ok(result);
    }

    //-----------------------------------------------------------------
    // Endpoint para criar um novo post
    // POST /api/posts
    [HttpPost]
    public IActionResult CreatePost(BlogPost post)
    {
        // Adiciona o post no banco
        context.Posts.Add(post);

        // Salva as alterações
        context.SaveChanges();

        return Ok(post);
    }


    //-----------------------------------------------------------------
    // Endpoint para buscar um post específico
    // GET /api/posts/{id}
    [HttpGet]
    [Route("{id:int}")]
    public IActionResult GetPostById(int id)
    {
        // Busca o post pelo ID e inclui os comentários associados a ele
        var post = context.Posts
            .Include(p => p.Comments)
            .FirstOrDefault(p => p.Id == id);

        // Verifica se o post existe
        if (post is null)
        {
            return NotFound();
        }

        return Ok(post);
    }

    // Endpoint para adicionar comentário em um post
    // POST /api/posts/{id}/comments
    [HttpPost]
    [Route("{id:int}/comments")]
    public IActionResult AddComment(int id, Comment comment)
    {
        // Busca o post pelo ID
        var post = context.Posts.FirstOrDefault(p => p.Id == id);

        // Verifica se o post existe
        if (post is null)
        {
            return NotFound();
        }

        // Associa o comentário ao post
        comment.BlogPostId = id;

        // Adiciona o comentário
        context.Comments.Add(comment);

        context.SaveChanges();

        return Ok(comment);
    }
}