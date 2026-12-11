using Domain.Tags;

namespace Tests.Data.Tags;

public static class TagsData
{
    public static Tag MainTag() => Tag.New(TagId.New(), "Soups");

    public static Tag SecondTag() => Tag.New(TagId.New(), "Lunch");

    public static Tag ThirdTag() => Tag.New(TagId.New(), "Vegetarian");
}