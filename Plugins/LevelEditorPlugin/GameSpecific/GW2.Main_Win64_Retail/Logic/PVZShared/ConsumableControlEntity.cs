using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConsumableControlEntityData")]
	public class ConsumableControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConsumableControl";
		public override dynamic Realm => Data.Realm;

		public ConsumableControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

