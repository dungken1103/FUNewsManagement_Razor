using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public partial class Comment
{
    public int CommentId { get; set; }

    public string NewsArticleId { get; set; } = null!;

    public short AuthorId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public virtual SystemAccount Author { get; set; } = null!;

    public virtual NewsArticle NewsArticle { get; set; } = null!;
}
