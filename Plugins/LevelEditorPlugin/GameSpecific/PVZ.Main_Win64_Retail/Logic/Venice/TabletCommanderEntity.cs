using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TabletCommanderEntityData")]
	public class TabletCommanderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TabletCommander";
		public override dynamic Realm => Data.Realm;

		public TabletCommanderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

