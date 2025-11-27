using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiSwipeItemTest.models
{
    public class ItemModel
    {
        public ItemModel(int id, string title, string description)
        {
            Id = id;
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Description = description ?? throw new ArgumentNullException(nameof(description));
        }

        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";


    }
}
