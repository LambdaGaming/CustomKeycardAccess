using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace CustomKeycardAccess;

internal class CustomKeycardAccess : Plugin<Config>
{
	public override string Name => "Custom Keycard Access";
	public override string Description => "Change what keycards open what doors";
	public override string Author { get; } = "OPGman";
    public override Version Version => new( 2, 0, 0 );
    public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static CustomKeycardAccess Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
