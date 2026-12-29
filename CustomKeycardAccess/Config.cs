using System.ComponentModel;

namespace CustomKeycardAccess;

public class Config
{
	[Description( "List of doors and their new permissions. Needs to be in the following format: DoorName: - 'Permissions'. Separate multiple permissions with a space." )]
	public Dictionary<string, string> Permissions { get; set; } = new Dictionary<string, string> {
		{ "Generator", "ContainmentLevelTwo" },
	};
}
