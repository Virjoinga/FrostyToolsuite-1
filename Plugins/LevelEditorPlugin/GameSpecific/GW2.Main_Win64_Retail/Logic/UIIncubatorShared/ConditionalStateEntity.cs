using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalStateEntityData")]
	public class ConditionalStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalState";
		public override dynamic Realm => Data.Realm;

		public ConditionalStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

