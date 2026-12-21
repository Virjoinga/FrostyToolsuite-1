using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TextSequenceEntityData")]
	public class TextSequenceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TextSequence";
		public override dynamic Realm => Data.Realm;

		public TextSequenceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

