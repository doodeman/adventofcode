
namespace Day2;

public class Day2Test
{
    [Fact]
    public void DistancesShouldBeCorrect()
    {
        Assert.Equal(6, Day2.GetDist('r', 'r'));
        Assert.Equal(1, Day2.GetDist('r', 'o'));

        Assert.Equal(6, Day2.GetTotalDist("r"));
        Assert.Equal(11, Day2.GetTotalDist("roygbv"));
        Assert.Equal(30, Day2.GetTotalDist("vbgyor"));
        Assert.Equal(35, Day2.GetTotalDist("vvvvvv"));

        Assert.Equal("rvvvbg", Day2.Optimize("vrvbvg"));

        //Assert.Equal(33, Day2.GetTotalDist("vrvbvg"));
    }
}
