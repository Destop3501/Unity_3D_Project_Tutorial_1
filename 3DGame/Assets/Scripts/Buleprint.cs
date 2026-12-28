public class Buleprint
{
    public string itemName { get; private set; }
    public int numOfRequirements { get; private set; }

    public string req1 { get; private set; }
    public int req1amount { get; private set; }

    public string req2 { get; private set; }
    public int req2amount { get; private set; }

    public string req3 { get; private set; }
    public int req3amount { get; private set; }

    // 1 Requirement Blueprint
    public Buleprint(string name, string req1, int req1amount)
    {
        itemName = name;
        numOfRequirements = 1;

        this.req1 = req1;
        this.req1amount = req1amount;
    }

    // 2 Requirements Blueprint
    public Buleprint(string name, string req1, int req1amount, string req2, int req2amount)
    {
        itemName = name;
        numOfRequirements = 2;

        this.req1 = req1;
        this.req1amount = req1amount;

        this.req2 = req2;
        this.req2amount = req2amount;
    }

    // 2 Requirements Blueprint (alternate parameter order)
    public Buleprint(string name, string req1, string req2, int req1amount, int req2amount)
        : this(name, req1, req1amount, req2, req2amount)
    {
    }

    // 3 Requirements Blueprint
    public Buleprint(string name, string req1, int req1amount, string req2, int req2amount, string req3, int req3amount)
    {
        itemName = name;
        numOfRequirements = 3;

        this.req1 = req1;
        this.req1amount = req1amount;

        this.req2 = req2;
        this.req2amount = req2amount;

        this.req3 = req3;
        this.req3amount = req3amount;
    }
}
