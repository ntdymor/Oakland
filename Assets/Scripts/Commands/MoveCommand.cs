using UnityEngine;

[CreateAssetMenu(fileName = "Move Command", menuName = "Units/Commands/Move", order = 100)]
public class MoveCommand : BaseCommand
{
    [SerializeField] private float radiusMultiplier = 2.0f;
    private int unitsOnLayer = 0;
    private int maxUnitsOnLayer = 1;
    private float circleRadius = 0;
    private float radialOffset = 0;

    public override bool CanHandle(CommandContext context)
    {
        return context.commandable is AbstractUnit;
    }

    public override void Handle(CommandContext context)
    {
        if(context.unitIndex == 0)
        {
            unitsOnLayer = 0;
            maxUnitsOnLayer = 1;
            circleRadius = 0;
            radialOffset = 0;
}

        IMoveable moveable = (IMoveable)context.commandable;
        AbstractUnit unit = (AbstractUnit)context.commandable;

        Vector3 targetPosition = new(
                    context.hit.point.x + circleRadius * Mathf.Cos(radialOffset * unitsOnLayer),
                    context.hit.point.y,
                    context.hit.point.z + circleRadius * Mathf.Sin(radialOffset * unitsOnLayer)
                 );
        moveable.MoveTo(targetPosition);
        unitsOnLayer++;

        if (unitsOnLayer >= maxUnitsOnLayer)
        {
            unitsOnLayer = 0;
            circleRadius += unit.AgentRadius * radiusMultiplier;
            maxUnitsOnLayer = Mathf.FloorToInt(2 * Mathf.PI * circleRadius / (unit.AgentRadius * 2));
            radialOffset = 2 * Mathf.PI / maxUnitsOnLayer;
        }


    }
}
