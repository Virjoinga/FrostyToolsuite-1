using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleInfoEntityData")]
	public class VehicleInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleInfo";

		public VehicleInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

