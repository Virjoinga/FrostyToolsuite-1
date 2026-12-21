using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LanguageEntityData")]
	public class LanguageEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Language";

		public LanguageEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

