using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UISpectatorEntityData")]
	public class UISpectatorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectator";

		public UISpectatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

