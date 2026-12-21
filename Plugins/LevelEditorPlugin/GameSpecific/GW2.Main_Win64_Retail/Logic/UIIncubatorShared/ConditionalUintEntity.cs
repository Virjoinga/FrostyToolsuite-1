using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalUintEntityData")]
	public class ConditionalUintEntity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalUint";
		public override dynamic Realm => Data.Realm;

		public ConditionalUintEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

