using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientRegionSelectEntityData")]
	public class ClientRegionSelectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientRegionSelect";

		public ClientRegionSelectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

