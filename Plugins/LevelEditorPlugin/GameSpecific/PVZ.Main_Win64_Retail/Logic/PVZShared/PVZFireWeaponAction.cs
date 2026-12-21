using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZFireWeaponActionData")]
	public class PVZFireWeaponAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZFireWeaponAction";

		public PVZFireWeaponAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

