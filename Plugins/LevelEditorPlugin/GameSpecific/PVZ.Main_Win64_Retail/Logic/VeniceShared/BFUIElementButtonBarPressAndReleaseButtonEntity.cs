using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFUIElementButtonBarPressAndReleaseButtonEntityData")]
	public class BFUIElementButtonBarPressAndReleaseButtonEntity : BFUIElementButtonBarButtonEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFUIElementButtonBarPressAndReleaseButton";

		public BFUIElementButtonBarPressAndReleaseButtonEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

