using Grpc.Core;

namespace GameService.Services;

public class GameController(ILogger<GameController> logger) : 
{
    public override Task<PermissionStatus> RollDice(EyesRolled request, ServerCallContext context)
    {
        logger.LogInformation("Rolling two dice with {dice_a_eyes} and {dice_b_eyes}.", request.dice_a_eyes, request.dice_b_eyes);
        var totalEyes = request.dice_a_eyes + request.dice_b_eyes;
        var status = totalEyes switch
        {
            2 => "Snake Eyes! Move back 2 spaces.",
            3 => "Ace Deuce! Move back 1 space.",
            7 => "Lucky Seven! Move forward 7 spaces.",
            11 => "Yo Eleven! Move forward 11 spaces.",
            12 => "Box Cars! Move forward 10 spaces.",
            _ => $"You rolled a {totalEyes}. Move forward {totalEyes} spaces."
        };

        return Task.FromResult(new PermissionStatus
        {
            Status = status
        });
    }
}