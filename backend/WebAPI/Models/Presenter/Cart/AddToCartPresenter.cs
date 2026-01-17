using Core.Entities;

namespace Presentation.Models.Presenter.Cart
{
    public class AddToCartPresenter
    { public int UserId { get; set; }
       public int ProductId { get; set; }
       public int Quantity { get; set; }
       public int IsWishlist { get; set; }
    }
}
