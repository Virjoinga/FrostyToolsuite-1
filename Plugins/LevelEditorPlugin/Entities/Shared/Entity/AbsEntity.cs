using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "AbsEntityData")]
	public class AbsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Abs";
		public override dynamic Realm => Data.Realm;

		public AbsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

