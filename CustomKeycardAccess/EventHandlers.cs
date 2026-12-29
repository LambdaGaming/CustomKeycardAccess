using Interactables.Interobjects.DoorUtils;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Enums;
using LabApi.Features.Wrappers;
using static CustomKeycardAccess.CustomKeycardAccess;

namespace CustomKeycardAccess;

public class EventHandlers : CustomEventsHandler
{
	private DoorPermissionFlags StringToFlag( string str ) => ( DoorPermissionFlags ) Enum.Parse( typeof( DoorPermissionFlags ), str );

	public override void OnServerRoundStarted()
	{
		foreach ( KeyValuePair<string, string> kv in Instance.Config.Permissions )
		{
			var split = kv.Value.Split( ' ' );

			if ( kv.Key == "ExperimentalWeaponLocker" )
			{
				foreach ( var obj in ExperimentalWeaponLocker.List )
				{
					foreach ( string str in split )
					{
						var perm = StringToFlag( str );
						obj.RequiredPermissions |= perm;
					}
				}
				return;
			}
			else if ( kv.Key == "Generator" )
			{
				foreach ( var obj in Generator.List )
				{
					foreach ( string str in split )
					{
						var perm = StringToFlag( str );
						obj.RequiredPermissions |= perm;
					}
				}
				return;
			}
			else if ( kv.Key == "LockerChamber" )
			{
				foreach ( var obj in Locker.List )
				{
					foreach ( var chamber in obj.Chambers )
					{
						foreach ( string str in split )
						{
							var perm = StringToFlag( str );
							chamber.RequiredPermissions |= perm;
						}
					}
				}
				return;
			}
			else if ( kv.Key == "PedestalLocker" )
			{
				foreach ( var obj in PedestalLocker.List )
				{
					foreach ( string str in split )
					{
						var perm = StringToFlag( str );
						obj.RequiredPermissions |= perm;
					}
				}
				return;
			}
			else if ( kv.Key == "RifleRackLocker" )
			{
				foreach ( var obj in RifleRackLocker.List )
				{
					foreach ( string str in split )
					{
						var perm = StringToFlag( str );
						obj.RequiredPermissions |= perm;
					}
				}
				return;
			}
			else if ( kv.Key == "WallCabinet" )
			{
				foreach ( var obj in WallCabinet.List )
				{
					foreach ( string str in split )
					{
						var perm = StringToFlag( str );
						obj.RequiredPermissions |= perm;
					}
				}
				return;
			}

			var name = ( DoorName ) Enum.Parse( typeof( DoorName ), kv.Key );
			var door = Door.Get( name );
			door?.Permissions = DoorPermissionFlags.None;
			foreach ( string str in split )
			{
				var perm = StringToFlag( str );
				door?.Permissions |= perm;
			}
		}
	}
}
