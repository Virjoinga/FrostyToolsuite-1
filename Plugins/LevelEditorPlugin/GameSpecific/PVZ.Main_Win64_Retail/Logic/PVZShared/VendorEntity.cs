using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VendorEntityData")]
	public class VendorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vendor";

		public VendorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

