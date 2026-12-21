using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFUIElementButtonBarButtonEntityData")]
	public class BFUIElementButtonBarButtonEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFUIElementButtonBarButton";

		public BFUIElementButtonBarButtonEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

