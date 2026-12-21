using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "Or4EntityData")]
	public class Or4Entity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Or4";
		public override dynamic Realm => Data.Realm;

		public Or4Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

