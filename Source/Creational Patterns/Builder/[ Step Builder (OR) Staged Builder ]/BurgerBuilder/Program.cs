public sealed class Burger {
    public List<string> Components {
        get;
    } = new();
    public string Describe() => string.Join(" | ", Components);
    public Burger Copy() {
        var copy = new Burger();
        copy.Components.AddRange(Components);
        return copy;
    }
}

public interface IBurgerFirstStage {
    IBurgerSecondStage WithBun();
}

public interface IBurgerSecondStage {
    IBurgerThirdStage WithPatty();
}

public interface IBurgerThirdStage {
    IBurgerReadyStage WithToppings();
}

public interface IBurgerReadyStage {
    Burger Build();
}

public sealed class BurgerBuilder : IBurgerFirstStage, IBurgerSecondStage, IBurgerThirdStage, IBurgerReadyStage {
    private readonly Burger _product = new();
    public static IBurgerFirstStage Start() => new BurgerBuilder();
    public IBurgerSecondStage WithBun() {
        _product.Components.Add("Sesame bun");
        return this;
    }
    public IBurgerThirdStage WithPatty() {
        _product.Components.Add("Beef patty");
        return this;
    }
    public IBurgerReadyStage WithToppings() {
        _product.Components.Add("Lettuce, tomato and sauce");
        return this;
    }
    public Burger Build() => _product.Copy();
}

public static class Program {
    public static void Main() {
        Burger item = BurgerBuilder.Start().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
