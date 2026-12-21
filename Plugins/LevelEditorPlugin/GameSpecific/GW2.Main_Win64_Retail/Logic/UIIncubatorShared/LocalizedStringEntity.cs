using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalizedStringEntityData")]
	public class LocalizedStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalizedString";

		public LocalizedStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

