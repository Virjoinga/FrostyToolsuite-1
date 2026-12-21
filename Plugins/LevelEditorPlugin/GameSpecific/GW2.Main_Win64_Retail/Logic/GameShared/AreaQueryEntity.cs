using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AreaQueryEntityData")]
	public class AreaQueryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AreaQuery";
		public override dynamic Realm => Data.Realm;

		public AreaQueryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

