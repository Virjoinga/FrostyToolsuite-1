using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFUIElement3SliceStatbarEntityData")]
	public class BFUIElement3SliceStatbarEntity : UIElementStatbarBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFUIElement3SliceStatbar";

		public BFUIElement3SliceStatbarEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

