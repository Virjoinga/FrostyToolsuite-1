using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SettableIntEntityData")]
	public class SettableIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SettableInt";
		public override dynamic Realm => Data.Realm;

		public SettableIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

