using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "FloatSelectEntityData")]
	public class FloatSelectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatSelect";
		public override dynamic Realm => Data.Realm;

		public FloatSelectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

