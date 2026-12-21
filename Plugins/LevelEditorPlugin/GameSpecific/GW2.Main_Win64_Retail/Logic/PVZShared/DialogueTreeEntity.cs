using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DialogueTreeEntityData")]
	public class DialogueTreeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DialogueTree";

		public DialogueTreeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

