using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAwardQueryEntityData")]
	public class PVZAwardQueryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAwardQuery";
		public override dynamic Realm => Data.Realm;

		public PVZAwardQueryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

