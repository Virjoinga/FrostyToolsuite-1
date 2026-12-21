using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalFloatEntityData")]
	public class ConditionalFloatEntity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalFloat";
		public override dynamic Realm => Data.Realm;

		public ConditionalFloatEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

