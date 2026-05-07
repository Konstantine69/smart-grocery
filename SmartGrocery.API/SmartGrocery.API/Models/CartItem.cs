using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SmartGrocery.API.Models;

[Table("cart_items")]
[Index("UserId", "ProductId", Name = "cart_items_user_id_product_id_key", IsUnique = true)]
public partial class CartItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [Column("product_id")]
    public int? ProductId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("added_at", TypeName = "timestamp without time zone")]
    public DateTime? AddedAt { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("CartItems")]
    public virtual Product? Product { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("CartItems")]
    public virtual User? User { get; set; }
}
