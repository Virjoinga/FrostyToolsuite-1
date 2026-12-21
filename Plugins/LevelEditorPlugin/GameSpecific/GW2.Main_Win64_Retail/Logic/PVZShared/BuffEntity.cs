using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BuffEntityData")]
	public class BuffEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Buff";
		public override dynamic Realm => Data.Realm;

		public BuffEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

