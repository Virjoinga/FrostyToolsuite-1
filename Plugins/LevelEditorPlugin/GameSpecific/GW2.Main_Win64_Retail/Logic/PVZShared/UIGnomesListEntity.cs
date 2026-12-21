using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIGnomesListEntityData")]
	public class UIGnomesListEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGnomesList";

		public UIGnomesListEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

