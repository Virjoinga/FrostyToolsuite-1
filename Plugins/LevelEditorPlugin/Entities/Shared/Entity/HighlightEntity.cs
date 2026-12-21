using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "HighlightEntityData")]
	public class HighlightEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Highlight";
		public override dynamic Realm => Data.Realm;

		public HighlightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

